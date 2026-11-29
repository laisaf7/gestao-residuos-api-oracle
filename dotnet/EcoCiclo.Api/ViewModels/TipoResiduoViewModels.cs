using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class TipoResiduoRequest
{
    public string Nome { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public string? CorIdentificacao { get; set; }

    public string DestinacaoCorreta { get; set; } = null!;

    public string? ImpactoAmbiental { get; set; }

    public bool? Ativo { get; set; }
}

public record TipoResiduoViewModel(
    long Id, string Nome, string Categoria, string? CorIdentificacao,
    string DestinacaoCorreta, string? ImpactoAmbiental, bool Ativo, decimal MoedasPorKg)
{
    public static readonly Expression<Func<TipoResiduo, TipoResiduoViewModel>> Projecao = t =>
        new(t.Id, t.Nome, t.Categoria, t.CorIdentificacao, t.DestinacaoCorreta, t.ImpactoAmbiental, t.Ativo, t.MoedasPorKg);
}
