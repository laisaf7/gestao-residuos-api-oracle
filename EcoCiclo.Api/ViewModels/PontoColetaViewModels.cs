using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class PontoColetaRequest
{
    public long? IdTipoResiduo { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }
    public string? Endereco { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? Cep { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public decimal? CapacidadeKg { get; set; }

    public decimal? LimiteAlertaPercentual { get; set; }
}

public record PontoColetaViewModel(
    long Id, long IdTipoResiduo, string NomeTipoResiduo, decimal MoedasPorKg,
    string Nome, string? Descricao, string? Endereco, string? Bairro, string? Cidade, string? Estado, string? Cep,
    decimal? Latitude, decimal? Longitude,
    decimal CapacidadeKg, decimal QuantidadeAtualKg, decimal PercentualOcupacao, decimal LimiteAlertaPercentual,
    StatusPonto Status, DateTime DataInstalacao, DateTime? DataUltimaColeta, bool Ativo, bool Artesao)
{
    public static readonly Expression<Func<PontoColeta, PontoColetaViewModel>> Projecao = p => new(
        p.Id, p.TipoResiduoId, p.TipoResiduo.Nome, p.TipoResiduo.MoedasPorKg,
        p.Nome, p.Descricao, p.Endereco, p.Bairro, p.Cidade, p.Estado, p.Cep,
        p.Latitude, p.Longitude,
        p.CapacidadeKg, p.QuantidadeAtualKg, p.PercentualOcupacao, p.LimiteAlertaPercentual,
        p.Status, p.DataInstalacao, p.DataUltimaColeta, p.Ativo, p.ArtesaoId != null);
}
