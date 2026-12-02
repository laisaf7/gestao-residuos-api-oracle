using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

public static class Paginacao
{
    /// <summary>
    /// Conta o total e busca so a pagina pedida (OFFSET/FETCH no Oracle).
    /// A consulta precisa vir ordenada, senao as paginas podem repetir registros.
    /// </summary>
    public static async Task<PaginaViewModel<T>> PaginarAsync<T>(this IQueryable<T> consulta, PaginacaoQuery p)
    {
        var total = await consulta.CountAsync();
        var itens = await consulta.Skip((p.Pagina - 1) * p.Tamanho).Take(p.Tamanho).ToListAsync();
        return new PaginaViewModel<T>(itens, p.Pagina, p.Tamanho, total);
    }
}
