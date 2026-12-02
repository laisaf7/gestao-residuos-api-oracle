namespace EcoCiclo.Api.Models;

/// <summary>Conta de acesso com perfil (ADMIN, USER, ARTESAO) e saldo de EcoMoedas.</summary>
public class Usuario
{
    public long Id { get; set; }
    public string Username { get; set; } = null!;
    /// <summary>Hash BCrypt, nunca a senha em texto.</summary>
    public string SenhaHash { get; set; } = null!;
    public string Perfil { get; set; } = Perfis.Usuario;
    public bool Ativo { get; set; } = true;
    public decimal SaldoEcoMoedas { get; set; }
}
