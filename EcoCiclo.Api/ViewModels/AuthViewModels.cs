
namespace EcoCiclo.Api.ViewModels;

public class LoginRequest
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;
}

public record LoginViewModel(string Token, string Tipo, string Username, string Role);
