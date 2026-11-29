using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class EntregaQrRequest
{
    public long? IdPontoColeta { get; set; }

    public long? IdTipoResiduo { get; set; }

    public decimal? QuantidadeKg { get; set; }
}

public class ResgateRequest
{
    public string Codigo { get; set; } = null!;
}

public class PagamentoRequest
{
    public long? IdComercio { get; set; }

    public decimal? Valor { get; set; }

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
