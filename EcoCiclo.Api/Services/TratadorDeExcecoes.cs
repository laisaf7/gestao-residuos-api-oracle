using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>
/// Middleware global de excecoes (registrado com AddExceptionHandler + UseExceptionHandler):
/// converte as excecoes em respostas ProblemDetails (RFC 7807) com o status HTTP certo.
/// A resposta nunca leva stack trace nem a mensagem de excecoes inesperadas, em nenhum ambiente.
/// </summary>
public class TratadorDeExcecoes(IProblemDetailsService problemDetails, ILogger<TratadorDeExcecoes> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, titulo, detalhe) = ex switch
        {
            NaoEncontradoException => (404, "Nao encontrado", ex.Message),
            RegraNegocioException => (422, "Regra de negocio", ex.Message),
            AcessoNegadoException => (403, "Acesso negado", ex.Message),
            CredenciaisInvalidasException => (401, "Nao autenticado", ex.Message),
            // Pedido que o Kestrel nao consegue ler (ex.: corpo grande demais)
            BadHttpRequestException b => (b.StatusCode, "Requisicao invalida", "Nao foi possivel ler a requisicao"),
            DbUpdateException => (409, "Conflito",
                "Violacao de integridade de dados (registro duplicado ou vinculado a outros registros)"),
            _ => (500, "Erro interno", "Erro interno inesperado"),
        };
        // Detalhes do erro inesperado ficam so no log, nunca na resposta
        if (status >= 500) log.LogError(ex, "Erro nao tratado em {Caminho}", http.Request.Path);

        http.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = ex,
            ProblemDetails = new ProblemDetails { Status = status, Title = titulo, Detail = detalhe, Instance = http.Request.Path },
        });
    }
}
