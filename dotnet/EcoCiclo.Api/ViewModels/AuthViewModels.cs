using System.ComponentModel.DataAnnotations;

namespace EcoCiclo.Api.ViewModels;

public class LoginRequest
{
    [Required(ErrorMessage = "O usuario e obrigatorio")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "A senha e obrigatoria")]
    public string Password { get; set; } = null!;
}

public record LoginViewModel(string Token, string Tipo, string Username, string Role);
