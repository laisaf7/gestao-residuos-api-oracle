using System.Text.Json;

namespace EcoCiclo.Api.Services;

/// <summary>Endereco devolvido pelo ViaCEP (https://viacep.com.br).</summary>
public record EnderecoCep(string? Logradouro, string? Bairro, string? Cidade, string? Uf);

/// <summary>Integracao externa: consulta o endereco de um CEP no ViaCEP.</summary>
public class ViaCepService(HttpClient http, ILogger<ViaCepService> log)
{
    /// <returns>O endereco; nulo se o ViaCEP estiver fora do ar (quem chama segue sem ele).</returns>
    /// <exception cref="RegraNegocioException">CEP com formato valido, mas que nao existe.</exception>
    public async Task<EnderecoCep?> BuscarAsync(string cep)
    {
        var digitos = cep.Replace("-", "");
        JsonElement json;
        try
        {
            json = await http.GetFromJsonAsync<JsonElement>($"{digitos}/json/");
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            log.LogWarning(e, "ViaCEP indisponivel para o CEP {Cep}; seguindo sem preencher o endereco", digitos);
            return null;
        }

        // CEP inexistente: o ViaCEP responde 200 com {"erro": true} (ou "true")
        if (json.TryGetProperty("erro", out _)) throw new RegraNegocioException($"CEP {cep} nao encontrado");

        string? Campo(string nome) =>
            json.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String && v.GetString() is { Length: > 0 } s ? s : null;
        return new EnderecoCep(Campo("logradouro"), Campo("bairro"), Campo("localidade"), Campo("uf"));
    }
}
