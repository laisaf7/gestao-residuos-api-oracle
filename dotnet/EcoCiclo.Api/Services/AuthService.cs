using System.Text;
using EcoCiclo.Api.Data;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EcoCiclo.Api.Services;

/// <summary>Configuracao do JWT (secao "Jwt" do appsettings; o Secret vem de variavel de ambiente).</summary>
public class JwtOptions
{
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string Secret { get; set; } = null!;
    public int ExpiracaoMinutos { get; set; } = 60;

    public SymmetricSecurityKey Chave() => new(Encoding.UTF8.GetBytes(Secret));
}

public class AuthService(AppDbContext db, JwtOptions jwt)
{
    public async Task<LoginViewModel> LoginAsync(LoginRequest r)
    {
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Username.ToUpper() == r.Username.ToUpper());
        // Mesma resposta para usuario inexistente e senha errada: nao revela quais usernames existem
        if (usuario == null || !usuario.Ativo || !BCrypt.Net.BCrypt.Verify(r.Password, usuario.SenhaHash))
            throw new CredenciaisInvalidasException();

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Expires = DateTime.UtcNow.AddMinutes(jwt.ExpiracaoMinutos),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = usuario.Username,
                ["role"] = usuario.Perfil,
            },
            SigningCredentials = new SigningCredentials(jwt.Chave(), SecurityAlgorithms.HmacSha256),
        });
        return new LoginViewModel(token, "Bearer", usuario.Username, usuario.Perfil);
    }
}
