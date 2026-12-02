using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EcoCiclo.Api.Validators;

/// <summary>
/// Monta o 400 de entrada invalida no mesmo formato ProblemDetails dos outros erros,
/// com "errors": { "campo": ["mensagem", ...] }.
/// </summary>
public static class RespostaValidacao
{
    public static IActionResult Criar(ActionContext contexto)
    {
        var http = contexto.HttpContext;
        var erros = Traduzir(contexto.ModelState);

        var problema = http.RequestServices.GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(http, erros, StatusCodes.Status400BadRequest,
                title: "Dados invalidos",
                detail: "Um ou mais campos estao invalidos. Veja a lista em 'errors'.",
                instance: http.Request.Path);

        // JsonResult e nao ObjectResult: o [Produces("application/json")] dos controllers
        // sobrescreveria o content type de um ObjectResult
        return new JsonResult(problema)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentType = "application/problem+json",
        };
    }

    private static ModelStateDictionary Traduzir(ModelStateDictionary original)
    {
        var comErro = original.Where(e => e.Value?.Errors.Count > 0).ToList();
        var traduzido = new ModelStateDictionary();

        // JSON mal formado (ex.: texto num campo numerico) chega com chave "$.campo" e mensagem
        // em ingles com nome de tipo .NET. Nesse caso so esses erros voltam, com texto em portugues.
        var errosDeJson = comErro.Where(e => e.Key.StartsWith('$')).ToList();
        if (errosDeJson.Count > 0)
        {
            foreach (var (chave, _) in errosDeJson)
            {
                var campo = chave.TrimStart('$', '.');
                traduzido.AddModelError(campo == "" ? "corpo" : CamelCase(campo), "Valor com formato invalido");
            }
            return traduzido;
        }

        // Chaves em camelCase, iguais aos campos do JSON e da query (idPontoColeta, nao IdPontoColeta)
        foreach (var (chave, entrada) in comErro)
            foreach (var erro in entrada!.Errors)
                traduzido.AddModelError(CamelCase(chave), erro.ErrorMessage);
        return traduzido;
    }

    // "Itens[0].Nome" -> "itens[0].nome"
    private static string CamelCase(string chave) =>
        string.Join('.', chave.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
