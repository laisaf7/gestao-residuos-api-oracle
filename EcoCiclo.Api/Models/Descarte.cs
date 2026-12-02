namespace EcoCiclo.Api.Models;

/// <summary>Entrega de residuo em um ponto de coleta.</summary>
public class Descarte
{
    public long Id { get; set; }
    public long PontoColetaId { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
    public long TipoResiduoId { get; set; }
    public TipoResiduo TipoResiduo { get; set; } = null!;
    public DateTime DataDescarte { get; set; } = DateTime.Today;
    public decimal QuantidadeKg { get; set; }
    public string? Origem { get; set; }
    public bool DescarteCorreto { get; set; } = true;
    public string? Observacao { get; set; }
    public long? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
