using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.Validators;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EcoCiclo.Api.Tests;

/// <summary>Todos os erros saem como ProblemDetails, com o status certo.</summary>
public class TratamentoErrosTests(EcoCicloFactory factory) : IClassFixture<EcoCicloFactory>
{
    private static async Task<JsonElement> LerProblema(HttpResponseMessage response, HttpStatusCode esperado)
    {
        Assert.Equal(esperado, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var corpo = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)esperado, corpo.GetProperty("status").GetInt32());
        return corpo;
    }

    [Fact]
    public async Task Campos_invalidos_retornam_400_com_a_lista_de_campos()
    {
        var client = await factory.ClienteLogadoAsync();

        var response = await client.PostAsJsonAsync("/api/pontos-coleta", new { estado = "Sao Paulo", latitude = 100 });

        var erros = (await LerProblema(response, HttpStatusCode.BadRequest)).GetProperty("errors");
        foreach (var campo in new[] { "idTipoResiduo", "nome", "capacidadeKg", "estado", "latitude", "longitude" })
            Assert.True(erros.TryGetProperty(campo, out _), $"faltou o campo {campo}");
        Assert.Equal("O nome e obrigatorio", erros.GetProperty("nome")[0].GetString());
    }

    [Fact]
    public async Task Json_com_tipo_errado_retorna_400_em_portugues()
    {
        var client = await factory.ClienteLogadoAsync();

        var response = await client.PostAsync("/api/descartes", new StringContent(
            """{ "idPontoColeta": 1, "idTipoResiduo": 1, "quantidadeKg": "muito" }""", Encoding.UTF8, "application/json"));

        var erros = (await LerProblema(response, HttpStatusCode.BadRequest)).GetProperty("errors");
        Assert.Equal("Valor com formato invalido", erros.GetProperty("quantidadeKg")[0].GetString());
    }

    [Fact]
    public async Task Paginacao_fora_do_limite_retorna_400()
    {
        var client = await factory.ClienteLogadoAsync();

        var response = await client.GetAsync("/api/pontos-coleta?pagina=1&tamanho=51");

        var erros = (await LerProblema(response, HttpStatusCode.BadRequest)).GetProperty("errors");
        Assert.True(erros.TryGetProperty("tamanho", out _), erros.ToString());
    }

    [Fact]
    public async Task Pagina_traz_itens_e_totais()
    {
        var client = await factory.ClienteLogadoAsync();
        foreach (var nome in new[] { "VIDRO", "METAL" })
            (await client.PostAsJsonAsync("/api/tipos-residuo",
                new { nome = $"{nome}-{Guid.NewGuid():N}", categoria = "RECICLAVEL", destinacaoCorreta = "Coleta seletiva" }))
                .EnsureSuccessStatusCode();

        var tudo = await client.GetFromJsonAsync<JsonElement>("/api/tipos-residuo?pagina=1&tamanho=50");
        var total = tudo.GetProperty("totalItens").GetInt32();
        var pagina = await client.GetFromJsonAsync<JsonElement>("/api/tipos-residuo?pagina=2&tamanho=1");

        Assert.Equal(2, pagina.GetProperty("pagina").GetInt32());
        Assert.Equal(1, pagina.GetProperty("tamanho").GetInt32());
        Assert.Equal(total, pagina.GetProperty("totalItens").GetInt32());
        Assert.Equal(total, pagina.GetProperty("totalPaginas").GetInt32());
        // Ordenacao estavel por id: a pagina 2 de tamanho 1 e o segundo item da lista completa
        Assert.Equal(tudo.GetProperty("itens")[1].GetProperty("id").GetInt64(),
            pagina.GetProperty("itens")[0].GetProperty("id").GetInt64());
    }

    [Fact]
    public async Task Registro_inexistente_retorna_404()
    {
        var client = await factory.ClienteLogadoAsync();

        var response = await client.GetAsync("/api/tipos-residuo/999999");

        await LerProblema(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Regra_de_negocio_violada_retorna_422()
    {
        var client = await factory.ClienteLogadoAsync();

        // PAPEL ja existe nos dados do teste
        var response = await client.PostAsJsonAsync("/api/tipos-residuo",
            new { nome = "PAPEL", categoria = "RECICLAVEL", destinacaoCorreta = "Coleta seletiva" });

        var corpo = await LerProblema(response, (HttpStatusCode)422);
        Assert.Contains("PAPEL", corpo.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Erro_inesperado_retorna_500_sem_detalhes_e_vai_para_o_log()
    {
        var log = new LoggerDeTeste();
        var servicos = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = servicos };
        http.Response.Body = new MemoryStream();
        var tratador = new TratadorDeExcecoes(servicos.GetRequiredService<IProblemDetailsService>(), log);

        await tratador.TryHandleAsync(http, new InvalidOperationException("senha do banco: segredo"), default);

        Assert.Equal(500, http.Response.StatusCode);
        http.Response.Body.Position = 0;
        var corpo = await new StreamReader(http.Response.Body).ReadToEndAsync();
        Assert.DoesNotContain("segredo", corpo);
        Assert.DoesNotContain("InvalidOperationException", corpo);
        Assert.Equal(LogLevel.Error, log.Nivel);
        Assert.IsType<InvalidOperationException>(log.Excecao);
    }

    [Theory]
    [InlineData("PIX", false)]
    [InlineData("VOUCHER", true)]
    public void Pagamento_aceita_so_tipos_conhecidos(string tipo, bool valido)
    {
        var resultado = new PagamentoRequestValidator().Validate(
            new PagamentoRequest { IdComercio = 1, Valor = 5, Tipo = tipo });
        Assert.Equal(valido, resultado.IsValid);
    }

    private class LoggerDeTeste : ILogger<TratadorDeExcecoes>
    {
        public LogLevel? Nivel;
        public Exception? Excecao;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => (Nivel, Excecao) = (logLevel, exception);
    }
}
