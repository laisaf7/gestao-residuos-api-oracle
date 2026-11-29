using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class TipoResiduoRequest
{
    [Required(ErrorMessage = "O nome e obrigatorio"), StringLength(100)]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "A categoria e obrigatoria"), StringLength(50)]
    public string Categoria { get; set; } = null!;

    [StringLength(30)]
    public string? CorIdentificacao { get; set; }

    [Required(ErrorMessage = "A destinacao correta e obrigatoria"), StringLength(300)]
    public string DestinacaoCorreta { get; set; } = null!;

    [StringLength(500)]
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
