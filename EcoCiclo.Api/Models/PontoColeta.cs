namespace EcoCiclo.Api.Models;

/// <summary>Ecoponto (ou atelie de artesao, quando ArtesaoId esta preenchido) que recebe um tipo de residuo.</summary>
public class PontoColeta
{
    public long Id { get; set; }
    public long TipoResiduoId { get; set; }
    public TipoResiduo TipoResiduo { get; set; } = null!;
    public string Nome { get; set; } = null!;
    public string? Descricao { get; set; }
    public string? Endereco { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? Cep { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal CapacidadeKg { get; set; }
    public decimal QuantidadeAtualKg { get; set; }
    public decimal PercentualOcupacao { get; set; }
    public decimal LimiteAlertaPercentual { get; set; } = 80;
    public StatusPonto Status { get; set; } = StatusPonto.DISPONIVEL;
    public DateTime DataInstalacao { get; set; } = DateTime.Today;
    public DateTime? DataUltimaColeta { get; set; }
    public bool Ativo { get; set; } = true;
    public long? ArtesaoId { get; set; }
    public Usuario? Artesao { get; set; }
}
