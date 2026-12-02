using System.Net;
using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace EcoCiclo.Api.Tests;

/// <summary>Integracao com o ViaCEP, sem rede: o HttpClient responde com um handler falso.</summary>
public class ViaCepTests
{
    private const string Paulista = """
        {"cep":"01310-100","logradouro":"Avenida Paulista","bairro":"Bela Vista","localidade":"São Paulo","uf":"SP"}
        """;

    [Fact]
    public async Task Criar_ponto_so_com_CEP_preenche_o_endereco_sem_sobrescrever_o_informado()
    {
        string? urlChamada = null;
        var (service, _) = await Criar(req => { urlChamada = req.RequestUri!.ToString(); return Json(Paulista); });

        var ponto = await service.CriarAsync(new PontoColetaRequest
            { IdTipoResiduo = 1, Nome = "Ponto", CapacidadeKg = 10, Cep = "01310-100", Bairro = "Meu bairro" });

        Assert.Equal("https://viacep.com.br/ws/01310100/json/", urlChamada);
        Assert.Equal("Avenida Paulista", ponto.Endereco);
        Assert.Equal("Meu bairro", ponto.Bairro);  // veio na requisicao, fica
        Assert.Equal("São Paulo", ponto.Cidade);
        Assert.Equal("SP", ponto.Estado);
    }

    [Theory]
    [InlineData("""{"erro": true}""")]
    [InlineData("""{"erro": "true"}""")]
    public async Task CEP_inexistente_retorna_regra_de_negocio(string resposta)
    {
        var (service, db) = await Criar(_ => Json(resposta));

        await Assert.ThrowsAsync<RegraNegocioException>(() => service.CriarAsync(
            new PontoColetaRequest { IdTipoResiduo = 1, Nome = "Ponto", CapacidadeKg = 10, Cep = "99999-999" }));
        Assert.Empty(db.PontosColeta);
    }

    [Fact]
    public async Task ViaCEP_fora_do_ar_nao_impede_o_cadastro()
    {
        var (service, _) = await Criar(_ => throw new HttpRequestException("sem rede"));

        var ponto = await service.CriarAsync(
            new PontoColetaRequest { IdTipoResiduo = 1, Nome = "Ponto", CapacidadeKg = 10, Cep = "01310-100" });

        Assert.Null(ponto.Endereco);
        Assert.Equal("01310-100", ponto.Cep);
    }

    [Fact]
    public async Task Endereco_completo_nao_consulta_o_ViaCEP()
    {
        var chamadas = 0;
        var (service, _) = await Criar(_ => { chamadas++; return Json(Paulista); });

        await service.CriarAsync(new PontoColetaRequest
        {
            IdTipoResiduo = 1, Nome = "Ponto", CapacidadeKg = 10, Cep = "01310-100",
            Endereco = "Rua A", Bairro = "B", Cidade = "C", Estado = "SP",
        });

        Assert.Equal(0, chamadas);
    }

    private static HttpResponseMessage Json(string corpo) =>
        new(HttpStatusCode.OK) { Content = new StringContent(corpo, System.Text.Encoding.UTF8, "application/json") };

    private static async Task<(PontoColetaService, AppDbContext)> Criar(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.TiposResiduo.Add(new TipoResiduo { Id = 1, Nome = "VIDRO", Categoria = "R", DestinacaoCorreta = "x" });
        await db.SaveChangesAsync();
        var http = new HttpClient(new HandlerFalso(responder)) { BaseAddress = new Uri("https://viacep.com.br/ws/") };
        return (new PontoColetaService(db, new ViaCepService(http, NullLogger<ViaCepService>.Instance)), db);
    }

    private class HandlerFalso(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(responder(request));
    }
}
