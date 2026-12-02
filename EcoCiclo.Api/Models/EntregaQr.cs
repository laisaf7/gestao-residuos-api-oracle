namespace EcoCiclo.Api.Models;

/// <summary>QR Code gerado na pesagem; ao ser lido pelo usuario vira EcoMoedas.</summary>
public class EntregaQr
{
    public long Id { get; set; }
    public string Codigo { get; set; } = null!;
    public long PontoColetaId { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
    public long TipoResiduoId { get; set; }
    public TipoResiduo TipoResiduo { get; set; } = null!;
    public decimal QuantidadeKg { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public long? UsuarioResgateId { get; set; }
    public Usuario? UsuarioResgate { get; set; }
    public DateTime? DataResgate { get; set; }
    /// <summary>Entrega em atelie: cupom de 50% ainda nao usado.</summary>
    public bool DescontoDisponivel { get; set; }
    /// <summary>Codigo de demonstracao: pode ser lido varias vezes.</summary>
    public bool Demo { get; set; }
}
