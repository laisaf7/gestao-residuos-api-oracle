namespace EcoCiclo.Api.Models;

/// <summary>Movimento na carteira de EcoMoedas (credito, voucher, pagamento...).</summary>
public class TransacaoMoeda
{
    public long Id { get; set; }
    public long UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = null!;
    public long? ComercioId { get; set; }
    public Comercio? Comercio { get; set; }
    public string? CodigoVoucher { get; set; }
    public DateTime DataTransacao { get; set; } = DateTime.Now;
}
