using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class DescarteRequest
{
    public long? IdPontoColeta { get; set; }

    public long? IdTipoResiduo { get; set; }

    public decimal? QuantidadeKg { get; set; }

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
