namespace EcoCiclo.Api.Models;

/// <summary>Recolhimento do material de um ponto (aberta automaticamente ao passar do limite).</summary>
public class Coleta
{
    public long Id { get; set; }
    public long PontoColetaId { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
    public DateTime DataSolicitacao { get; set; } = DateTime.Today;
    public DateTime? DataAgendada { get; set; }
    public DateTime? DataColeta { get; set; }
    public decimal? QuantidadeColetadaKg { get; set; }
    public StatusColeta Status { get; set; } = StatusColeta.SOLICITADA;
    public string? DestinoFinal { get; set; }
    public string? Observacao { get; set; }
}
