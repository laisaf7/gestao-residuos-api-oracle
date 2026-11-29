using EcoCiclo.Api.ViewModels;
using FluentValidation;

namespace EcoCiclo.Api.Validators;

// Um validador por ViewModel de entrada. Rodam automaticamente antes da action
// (AddFluentValidationAutoValidation); a falha vira 400 com a lista de campos invalidos.
// Mensagens sem WithMessage usam o texto padrao do FluentValidation em pt-BR.

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("O usuario e obrigatorio");
        RuleFor(x => x.Password).NotEmpty().WithMessage("A senha e obrigatoria");
    }
}

public class TipoResiduoRequestValidator : AbstractValidator<TipoResiduoRequest>
{
    public TipoResiduoRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("O nome e obrigatorio").MaximumLength(100);
        RuleFor(x => x.Categoria).NotEmpty().WithMessage("A categoria e obrigatoria").MaximumLength(50);
        RuleFor(x => x.CorIdentificacao).MaximumLength(30);
        RuleFor(x => x.DestinacaoCorreta).NotEmpty().WithMessage("A destinacao correta e obrigatoria").MaximumLength(300);
        RuleFor(x => x.ImpactoAmbiental).MaximumLength(500);
    }
}

public class PontoColetaRequestValidator : AbstractValidator<PontoColetaRequest>
{
    public PontoColetaRequestValidator()
    {
        RuleFor(x => x.IdTipoResiduo).NotNull().WithMessage("O id do tipo de residuo e obrigatorio").GreaterThan(0);
        RuleFor(x => x.Nome).NotEmpty().WithMessage("O nome e obrigatorio").MaximumLength(120);
        RuleFor(x => x.Descricao).MaximumLength(300);
        RuleFor(x => x.Endereco).MaximumLength(200);
        RuleFor(x => x.Bairro).MaximumLength(100);
        RuleFor(x => x.Cidade).MaximumLength(100);
        RuleFor(x => x.Estado).Matches("^[A-Za-z]{2}$").WithMessage("O estado deve ser a sigla com 2 letras (ex.: SP)");
        RuleFor(x => x.Cep).Matches(@"^\d{5}-?\d{3}$").WithMessage("O CEP deve ter o formato 00000-000");
        RuleFor(x => x.Latitude).InclusiveBetween(-90m, 90m);
        RuleFor(x => x.Longitude).InclusiveBetween(-180m, 180m);
        // Latitude e longitude so fazem sentido juntas
        RuleFor(x => x.Longitude).NotNull().When(x => x.Latitude != null)
            .WithMessage("Informe a longitude junto com a latitude");
        RuleFor(x => x.Latitude).NotNull().When(x => x.Longitude != null)
            .WithMessage("Informe a latitude junto com a longitude");
        RuleFor(x => x.CapacidadeKg).NotNull().WithMessage("A capacidade em Kg e obrigatoria")
            .GreaterThan(0).WithMessage("A capacidade deve ser maior que zero")
            .LessThanOrEqualTo(99999999.99m);
        RuleFor(x => x.LimiteAlertaPercentual).InclusiveBetween(0.01m, 100m)
            .WithMessage("O limite de alerta deve ficar entre 0,01 e 100");
    }
}

public class DescarteRequestValidator : AbstractValidator<DescarteRequest>
{
    public DescarteRequestValidator()
    {
        RuleFor(x => x.IdPontoColeta).NotNull().WithMessage("O id do ponto de coleta e obrigatorio").GreaterThan(0);
        RuleFor(x => x.IdTipoResiduo).NotNull().WithMessage("O id do tipo de residuo descartado e obrigatorio").GreaterThan(0);
        RuleFor(x => x.QuantidadeKg).NotNull().WithMessage("A quantidade descartada e obrigatoria")
            .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero")
            .LessThanOrEqualTo(99999999.99m);
        RuleFor(x => x.Origem).MaximumLength(100);
    }
}

public class ColetaRequestValidator : AbstractValidator<ColetaRequest>
{
    public ColetaRequestValidator()
    {
        RuleFor(x => x.IdPontoColeta).NotNull().WithMessage("O id do ponto de coleta e obrigatorio").GreaterThan(0);
        RuleFor(x => x.DataAgendada).GreaterThanOrEqualTo(_ => DateTime.Today)
            .When(x => x.DataAgendada != null)
            .WithMessage("A data agendada nao pode estar no passado");
        RuleFor(x => x.DestinoFinal).MaximumLength(300);
        RuleFor(x => x.Observacao).MaximumLength(500);
    }
}

public class ColetaUpdateRequestValidator : AbstractValidator<ColetaUpdateRequest>
{
    public ColetaUpdateRequestValidator()
    {
        // O conversor de enum do JSON aceita numeros (ex.: 99); aqui so passam valores existentes
        RuleFor(x => x.Status).IsInEnum().WithMessage("Status de coleta invalido");
        RuleFor(x => x.DestinoFinal).MaximumLength(300);
        RuleFor(x => x.Observacao).MaximumLength(500);
    }
}

public class EntregaQrRequestValidator : AbstractValidator<EntregaQrRequest>
{
    public EntregaQrRequestValidator()
    {
        RuleFor(x => x.IdPontoColeta).NotNull().WithMessage("O id do ponto de coleta e obrigatorio").GreaterThan(0);
        RuleFor(x => x.IdTipoResiduo).NotNull().WithMessage("O id do tipo de residuo e obrigatorio").GreaterThan(0);
        RuleFor(x => x.QuantidadeKg).NotNull().WithMessage("A quantidade e obrigatoria")
            .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero")
            .LessThanOrEqualTo(99999999.99m);
    }
}

public class ResgateRequestValidator : AbstractValidator<ResgateRequest>
{
    public ResgateRequestValidator()
    {
        RuleFor(x => x.Codigo).NotEmpty().WithMessage("O codigo do QR Code e obrigatorio").MaximumLength(36);
    }
}

public class PagamentoRequestValidator : AbstractValidator<PagamentoRequest>
{
    private static readonly string[] Tipos = ["VOUCHER", "TRANSFERENCIA"];

    public PagamentoRequestValidator()
    {
        RuleFor(x => x.IdComercio).NotNull().WithMessage("O id do comercio e obrigatorio").GreaterThan(0);
        RuleFor(x => x.Valor).NotNull().WithMessage("O valor e obrigatorio")
            .GreaterThan(0).WithMessage("O valor deve ser maior que zero")
            .LessThanOrEqualTo(9999999999.99m);
        // Stop: sem tipo, devolve so "obrigatorio", sem repetir "deve ser VOUCHER..."
        RuleFor(x => x.Tipo).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O tipo e obrigatorio")
            .Must(t => Tipos.Contains(t)).WithMessage("O tipo deve ser VOUCHER ou TRANSFERENCIA");
    }
}

public class PaginacaoQueryValidator : AbstractValidator<PaginacaoQuery>
{
    public PaginacaoQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThanOrEqualTo(1).WithMessage("A pagina comeca em 1");
        RuleFor(x => x.Tamanho).InclusiveBetween(1, PaginacaoQuery.TamanhoMaximo)
            .WithMessage($"O tamanho da pagina deve ficar entre 1 e {PaginacaoQuery.TamanhoMaximo}");
    }
}
