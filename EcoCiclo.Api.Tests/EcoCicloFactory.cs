using System.Net.Http.Headers;
using System.Net.Http.Json;
using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EcoCiclo.Api.Tests;

/// <summary>Sobe a API com banco em memoria no lugar do Oracle, ja com dados de exemplo.</summary>
public class EcoCicloFactory : WebApplicationFactory<Program>
{
    public const string SenhaPadrao = "senha123";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Tira o registro do Oracle feito no Program.cs
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            var nomeBanco = Guid.NewGuid().ToString();
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(nomeBanco));

            using var scope = services.BuildServiceProvider().CreateScope();
            Semear(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        });
    }

    /// <summary>Faz login e devolve um HttpClient que ja manda o token.</summary>
    public async Task<HttpClient> ClienteLogadoAsync(string username = "admin")
    {
        var client = CreateClient();
        var resposta = await client.PostAsJsonAsync("/api/auth/login", new { username, password = SenhaPadrao });
        resposta.EnsureSuccessStatusCode();
        var login = await resposta.Content.ReadFromJsonAsync<LoginResposta>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }

    private record LoginResposta(string Token);

    private static void Semear(AppDbContext db)
    {
        // workFactor baixo: o hash e so para o teste, e o padrao (11) deixaria cada login lento
        var hash = BCrypt.Net.BCrypt.HashPassword(SenhaPadrao, workFactor: 4);
        var admin = new Usuario { Username = "admin", SenhaHash = hash, Perfil = Perfis.Admin };
        var usuario = new Usuario { Username = "usuario", SenhaHash = hash, Perfil = Perfis.Usuario, SaldoEcoMoedas = 10 };

        var papel = new TipoResiduo { Nome = "PAPEL", Categoria = "RECICLAVEL", DestinacaoCorreta = "Coleta seletiva de papel", MoedasPorKg = 2 };
        var ponto = new PontoColeta { Nome = "Ponto Centro", TipoResiduo = papel, CapacidadeKg = 100, QuantidadeAtualKg = 10, PercentualOcupacao = 10 };

        db.AddRange(admin, usuario, papel, ponto,
            new Descarte { PontoColeta = ponto, TipoResiduo = papel, QuantidadeKg = 10, Usuario = usuario },
            new Coleta { PontoColeta = ponto, Status = StatusColeta.SOLICITADA },
            new Comercio { Nome = "Mercadinho da Vila", Categoria = "Mercado" });
        db.SaveChanges();
    }
}
