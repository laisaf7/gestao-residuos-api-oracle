using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class DescarteRequest
{
    [Required(ErrorMessage = "O id do ponto de coleta e obrigatorio")]
    public long? IdPontoColeta { get; set; }

    [Required(ErrorMessage = "O id do tipo de residuo descartado e obrigatorio")]
    public long? IdTipoResiduo { get; set; }

    [Required(ErrorMessage = "A quantidade descartada e obrigatoria")]
    [Range(0.01, 99999999.99, ErrorMessage = "A quantidade deve ser maior que zero")]
    public decimal? QuantidadeKg { get; set; }

    [StringLength(100)]
    public string? Origem { get; set; }
}

public record DescarteViewModel(
    long Id, long IdPontoColeta, string NomePontoColeta, long IdTipoResiduo, string NomeTipoResiduo,
    DateTime DataDescarte, decimal QuantidadeKg, string? Origem, bool DescarteCorreto, string? Observacao)
{
    public static readonly Expression<Func<Descarte, DescarteViewModel>> Projecao = d => new(
        d.Id, d.PontoColetaId, d.PontoColeta.Nome, d.TipoResiduoId, d.TipoResiduo.Nome,
        d.DataDescarte, d.QuantidadeKg, d.Origem, d.DescarteCorreto, d.Observacao);
}
