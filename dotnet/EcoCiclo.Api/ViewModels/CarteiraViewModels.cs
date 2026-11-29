using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class EntregaQrRequest
{
    [Required(ErrorMessage = "O id do ponto de coleta e obrigatorio")]
    public long? IdPontoColeta { get; set; }

    [Required(ErrorMessage = "O id do tipo de residuo e obrigatorio")]
    public long? IdTipoResiduo { get; set; }

    [Required(ErrorMessage = "A quantidade e obrigatoria")]
    [Range(0.01, 99999999.99, ErrorMessage = "A quantidade deve ser maior que zero")]
    public decimal? QuantidadeKg { get; set; }
}

public class ResgateRequest
{
    [Required(ErrorMessage = "O codigo do QR Code e obrigatorio"), StringLength(36)]
    public string Codigo { get; set; } = null!;
}

public class PagamentoRequest
{
    [Required(ErrorMessage = "O id do comercio e obrigatorio")]
    public long? IdComercio { get; set; }

    [Required(ErrorMessage = "O valor e obrigatorio")]
    [Range(0.01, 9999999999.99, ErrorMessage = "O valor deve ser maior que zero")]
    public decimal? Valor { get; set; }

    [Required(ErrorMessage = "O tipo e obrigatorio")]
    [RegularExpression("VOUCHER|TRANSFERENCIA", ErrorMessage = "O tipo deve ser VOUCHER ou TRANSFERENCIA")]
    public string Tipo { get; set; } = null!;
}

public record EntregaQrViewModel(string Codigo, string NomePontoColeta, string NomeTipoResiduo, decimal QuantidadeKg, decimal Moedas);

public record ResgateViewModel(
    string NomePontoColeta, string NomeTipoResiduo, decimal QuantidadeKg, bool DescarteCorreto,
    decimal MoedasCreditadas, decimal Saldo, bool DescontoAtelie);

public record TransacaoViewModel(long Id, TipoTransacao Tipo, decimal Valor, string Descricao, string? CodigoVoucher, DateTime DataTransacao)
{
    public static readonly Expression<Func<TransacaoMoeda, TransacaoViewModel>> Projecao = t =>
        new(t.Id, t.Tipo, t.Valor, t.Descricao, t.CodigoVoucher, t.DataTransacao);
}

public record CarteiraViewModel(decimal Saldo, decimal KgDesviados, IReadOnlyList<TransacaoViewModel> Transacoes, IReadOnlyList<long> AteliesComDesconto);

public record ComercioViewModel(long Id, string Nome, string Categoria, string? Descricao, string? Endereco, string? Bairro)
{
    public static readonly Expression<Func<Comercio, ComercioViewModel>> Projecao = c =>
        new(c.Id, c.Nome, c.Categoria, c.Descricao, c.Endereco, c.Bairro);
}
