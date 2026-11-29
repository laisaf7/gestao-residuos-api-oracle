using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EcoCiclo.Api.Tests;

/// <summary>Sobe a API em memoria. So chama rotas que nao tocam no banco.</summary>
public class EndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_retorna_200()
    {
        var response = await _client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
    }

    [Theory]
    [InlineData("/api/tipos-residuo")]
    [InlineData("/api/pontos-coleta")]
    [InlineData("/api/carteira")]
    [InlineData("/api/indicadores-sustentabilidade")]
    public async Task Rotas_da_api_exigem_token(string rota)
    {
        var response = await _client.GetAsync(rota);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Login_sem_dados_retorna_400()
    {
        var response = await _client.PostAsync("/api/auth/login",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
