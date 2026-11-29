using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class PontoColetaRequest
{
    [Required(ErrorMessage = "O id do tipo de residuo e obrigatorio")]
    public long? IdTipoResiduo { get; set; }

    [Required(ErrorMessage = "O nome e obrigatorio"), StringLength(120)]
    public string Nome { get; set; } = null!;

    [StringLength(300)] public string? Descricao { get; set; }
    [StringLength(200)] public string? Endereco { get; set; }
    [StringLength(100)] public string? Bairro { get; set; }
    [StringLength(100)] public string? Cidade { get; set; }
    [StringLength(2)] public string? Estado { get; set; }
    [StringLength(10)] public string? Cep { get; set; }

    [Range(-90.0, 90.0)] public decimal? Latitude { get; set; }
    [Range(-180.0, 180.0)] public decimal? Longitude { get; set; }

    [Required(ErrorMessage = "A capacidade em Kg e obrigatoria")]
    [Range(0.01, 99999999.99, ErrorMessage = "A capacidade deve ser maior que zero")]
    public decimal? CapacidadeKg { get; set; }

    [Range(0.01, 100.0, ErrorMessage = "O limite de alerta deve ficar entre 0,01 e 100")]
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
