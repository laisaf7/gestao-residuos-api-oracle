namespace EcoCiclo.Api.Models;

/// <summary>Material reciclavel (papel, plastico...) e quantas EcoMoedas rende por kg.</summary>
public class TipoResiduo
{
    public long Id { get; set; }
    public string Nome { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public string? CorIdentificacao { get; set; }
    public string DestinacaoCorreta { get; set; } = null!;
    public string? ImpactoAmbiental { get; set; }
    public bool Ativo { get; set; } = true;
    public decimal MoedasPorKg { get; set; } = 1;
}
