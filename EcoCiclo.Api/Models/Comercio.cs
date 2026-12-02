namespace EcoCiclo.Api.Models;

/// <summary>Comercio parceiro do bairro que aceita EcoMoedas.</summary>
public class Comercio
{
    public long Id { get; set; }
    public string Nome { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public string? Descricao { get; set; }
    public string? Endereco { get; set; }
    public string? Bairro { get; set; }
    public decimal SaldoRecebido { get; set; }
    public bool Ativo { get; set; } = true;
}
