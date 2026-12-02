
namespace EcoCiclo.Api.ViewModels;

/// <summary>Parametros de paginacao das listagens (?pagina=1&amp;tamanho=10).</summary>
public class PaginacaoQuery
{
    public const int TamanhoMaximo = 50;

    public int Pagina { get; set; } = 1;

    public int Tamanho { get; set; } = 10;
}

/// <summary>Uma pagina de resultados e os totais para navegar entre as paginas.</summary>
public record PaginaViewModel<T>(IReadOnlyList<T> Itens, int Pagina, int Tamanho, int TotalItens)
{
    public int TotalPaginas => (int)Math.Ceiling(TotalItens / (double)Tamanho);
}
