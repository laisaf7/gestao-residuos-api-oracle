using System.ComponentModel.DataAnnotations;

namespace EcoCiclo.Api.ViewModels;

/// <summary>Parametros de paginacao das listagens (?pagina=1&amp;tamanho=10).</summary>
public class PaginacaoQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "A pagina comeca em 1")]
    public int Pagina { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "O tamanho da pagina deve ficar entre 1 e 100")]
    public int Tamanho { get; set; } = 10;
}

/// <summary>Uma pagina de resultados e os totais para navegar entre as paginas.</summary>
public record PaginaViewModel<T>(IReadOnlyList<T> Itens, int Pagina, int Tamanho, int TotalItens)
{
    public int TotalPaginas => (int)Math.Ceiling(TotalItens / (double)Tamanho);
}
