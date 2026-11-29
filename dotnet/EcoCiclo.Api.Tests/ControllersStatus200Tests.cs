using System.Net.Http.Json;

namespace EcoCiclo.Api.Tests;

/// <summary>Um teste de status 200 por controller, no formato do exemplo do enunciado.</summary>
public class ControllersStatus200Tests(EcoCicloFactory factory) : IClassFixture<EcoCicloFactory>
{
    [Fact]
    public async Task AuthController_Login_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = factory.CreateClient();
        var request = "/api/auth/login";

        // Act
        var response = await client.PostAsJsonAsync(request, new { username = "admin", password = EcoCicloFactory.SenhaPadrao });

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Theory]
    [InlineData("/api/tipos-residuo")]                     // TiposResiduoController
    [InlineData("/api/pontos-coleta?pagina=1&tamanho=5")]  // PontosColetaController
    [InlineData("/api/descartes")]                         // DescartesController
    [InlineData("/api/coletas")]                           // ColetasController
    [InlineData("/api/indicadores-sustentabilidade")]      // IndicadoresController
    public async Task Get_ReturnsHttpStatusCode200(string request)
    {
        // Arrange
        var client = await factory.ClienteLogadoAsync();

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Escrita_com_perfil_USER_retorna_403_em_json()
    {
        var client = await factory.ClienteLogadoAsync("usuario");

        var response = await client.PostAsJsonAsync("/api/tipos-residuo",
            new { nome = "VIDRO", categoria = "RECICLAVEL", destinacaoCorreta = "Coleta de vidro" });

        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api/carteira")]   // CarteiraController
    [InlineData("/api/comercios")]  // CarteiraController
    [InlineData("/api/carteira/transacoes?pagina=1&tamanho=50")]  // CarteiraController
    public async Task CarteiraController_Get_ReturnsHttpStatusCode200(string request)
    {
        // Arrange
        var client = await factory.ClienteLogadoAsync("usuario");

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
    }
}
