using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>Carteira de EcoMoedas: gerar e resgatar QR Code, saldo e pagamentos no comercio.</summary>
public class CarteiraService(AppDbContext db, DescarteService descartes)
{
    /// <summary>Entrega em atelie de artesao rende 50% a mais de EcoMoedas.</summary>
    public const int BonusAteliePercentual = 50;

    public async Task<CarteiraViewModel> ConsultarAsync(string username)
    {
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Username.ToUpper() == username.ToUpper())
            ?? throw new NaoEncontradoException("Usuario nao encontrado");

        var kg = await db.Descartes.Where(d => d.UsuarioId == usuario.Id && d.DescarteCorreto).SumAsync(d => (decimal?)d.QuantidadeKg) ?? 0;
        var transacoes = await db.TransacoesMoeda.AsNoTracking()
            .Where(t => t.UsuarioId == usuario.Id)
            .OrderByDescending(t => t.DataTransacao).ThenByDescending(t => t.Id)
            .Take(20)
            .Select(TransacaoViewModel.Projecao)
            .ToListAsync();
        var atelies = await db.EntregasQr
            .Where(e => e.UsuarioResgateId == usuario.Id && e.DescontoDisponivel)
            .Select(e => e.PontoColetaId).Distinct().ToListAsync();

        return new CarteiraViewModel(usuario.SaldoEcoMoedas, kg, transacoes, atelies);
    }

    /// <summary>Extrato completo, paginado. Usa o indice IDX_TRANSACAO_USUARIO_DATA.</summary>
    public async Task<PaginaViewModel<TransacaoViewModel>> ListarTransacoesAsync(string username, PaginacaoQuery p)
    {
        var idUsuario = await db.Usuarios.Where(u => u.Username.ToUpper() == username.ToUpper()).Select(u => (long?)u.Id).FirstOrDefaultAsync()
            ?? throw new NaoEncontradoException("Usuario nao encontrado");

        return await db.TransacoesMoeda.AsNoTracking()
            .Where(t => t.UsuarioId == idUsuario)
            .OrderByDescending(t => t.DataTransacao).ThenByDescending(t => t.Id)
            .Select(TransacaoViewModel.Projecao)
            .PaginarAsync(p);
    }

    /// <param name="artesao">Username quando quem gera e artesao (so no proprio atelie); nulo para o admin.</param>
    public async Task<EntregaQrViewModel> GerarQrAsync(EntregaQrRequest r, string? artesao)
    {
        var ponto = await db.PontosColeta.Include(p => p.Artesao).FirstOrDefaultAsync(p => p.Id == r.IdPontoColeta)
            ?? throw PontoColetaService.NaoEncontrado(r.IdPontoColeta!.Value);
        if (artesao != null && !string.Equals(ponto.Artesao?.Username, artesao, StringComparison.OrdinalIgnoreCase))
            throw new AcessoNegadoException("O artesao so registra entregas no proprio atelie");

        var tipo = await db.TiposResiduo.FindAsync(r.IdTipoResiduo)
            ?? throw new NaoEncontradoException($"Tipo de residuo nao encontrado com id {r.IdTipoResiduo}");
        if (ponto.TipoResiduoId != tipo.Id)
            throw new RegraNegocioException($"O ponto '{ponto.Nome}' nao aceita o residuo {tipo.Nome}");

        var entrega = new EntregaQr
        {
            Codigo = Guid.NewGuid().ToString(),
            PontoColetaId = ponto.Id,
            TipoResiduoId = tipo.Id,
            QuantidadeKg = r.QuantidadeKg!.Value,
            DataCriacao = DateTime.Now,
        };
        db.EntregasQr.Add(entrega);
        await db.SaveChangesAsync();
        return new EntregaQrViewModel(entrega.Codigo, ponto.Nome, tipo.Nome, entrega.QuantidadeKg,
            Moedas(entrega.QuantidadeKg, tipo.MoedasPorKg, ponto.ArtesaoId != null));
    }

    public async Task<ResgateViewModel> ResgatarAsync(string username, string codigo)
    {
        await using var tx = await db.Database.BeginTransactionAsync();

        // FOR UPDATE: duas leituras simultaneas do mesmo QR nao podem creditar duas vezes
        var entrega = (await db.EntregasQr.FromSql($"SELECT * FROM ENTREGA_QR WHERE CODIGO = {codigo} FOR UPDATE").ToListAsync())
            .FirstOrDefault() ?? throw new NaoEncontradoException("QR Code invalido");

        if (entrega.Demo)
        {
            // Codigo de demonstracao: cada leitura vira uma entrega nova, para poder repetir em qualquer conta
            entrega = new EntregaQr
            {
                Codigo = Guid.NewGuid().ToString(),
                PontoColetaId = entrega.PontoColetaId,
                TipoResiduoId = entrega.TipoResiduoId,
                QuantidadeKg = entrega.QuantidadeKg,
                DataCriacao = DateTime.Now,
            };
            db.EntregasQr.Add(entrega);
        }
        if (entrega.UsuarioResgateId != null) throw new RegraNegocioException("Este QR Code ja foi utilizado");

        var usuario = await UsuarioComLockAsync(username);
        var descarte = await descartes.RegistrarAsync(new DescarteRequest
        {
            IdPontoColeta = entrega.PontoColetaId,
            IdTipoResiduo = entrega.TipoResiduoId,
            QuantidadeKg = entrega.QuantidadeKg,
            Origem = "App EcoCiclo",
        }, usuario.Id);

        var ponto = (await db.PontosColeta.FindAsync(entrega.PontoColetaId))!;
        var tipo = (await db.TiposResiduo.FindAsync(entrega.TipoResiduoId))!;
        var atelie = ponto.ArtesaoId != null;
        var correto = descarte.DescarteCorreto;

        entrega.UsuarioResgateId = usuario.Id;
        entrega.DataResgate = DateTime.Now;
        // Entrega correta em atelie vira cupom de desconto nos produtos de la
        entrega.DescontoDisponivel = correto && atelie;

        var moedas = correto ? Moedas(entrega.QuantidadeKg, tipo.MoedasPorKg, atelie) : 0;
        if (correto)
        {
            usuario.SaldoEcoMoedas += moedas;
            db.TransacoesMoeda.Add(new TransacaoMoeda
            {
                UsuarioId = usuario.Id,
                Tipo = TipoTransacao.CREDITO,
                Valor = moedas,
                Descricao = $"Entrega de {entrega.QuantidadeKg} kg em {ponto.Nome}" + (atelie ? $" (bonus atelie +{BonusAteliePercentual}%)" : ""),
                DataTransacao = DateTime.Now,
            });
        }

        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return new ResgateViewModel(ponto.Nome, tipo.Nome, entrega.QuantidadeKg, correto, moedas, usuario.SaldoEcoMoedas, correto && atelie);
    }

    public async Task<TransacaoViewModel> PagarAsync(string username, PagamentoRequest r)
    {
        await using var tx = await db.Database.BeginTransactionAsync();

        var usuario = await UsuarioComLockAsync(username);
        var comercio = (await db.Comercios.FromSql($"SELECT * FROM COMERCIO WHERE ID_COMERCIO = {r.IdComercio} FOR UPDATE").ToListAsync())
            .FirstOrDefault(c => c.Ativo) ?? throw new NaoEncontradoException("Comercio nao encontrado");

        var valor = r.Valor!.Value;
        Debitar(usuario, valor);

        var tipo = Enum.Parse<TipoTransacao>(r.Tipo);
        var voucher = tipo == TipoTransacao.VOUCHER;
        // Voucher e trocado depois na loja; transferencia ja entra no saldo do comercio
        if (!voucher) comercio.SaldoRecebido += valor;

        var transacao = new TransacaoMoeda
        {
            UsuarioId = usuario.Id,
            Tipo = tipo,
            Valor = valor,
            Descricao = (voucher ? "Voucher para " : "Transferencia para ") + comercio.Nome,
            ComercioId = comercio.Id,
            CodigoVoucher = voucher ? Guid.NewGuid().ToString("N")[..12].ToUpperInvariant() : null,
            DataTransacao = DateTime.Now,
        };
        db.TransacoesMoeda.Add(transacao);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return new TransacaoViewModel(transacao.Id, transacao.Tipo, transacao.Valor, transacao.Descricao, transacao.CodigoVoucher, transacao.DataTransacao);
    }

    public Task<PaginaViewModel<ComercioViewModel>> ListarComerciosAsync(string? categoria, PaginacaoQuery p)
    {
        var consulta = db.Comercios.AsNoTracking().Where(c => c.Ativo);
        if (!string.IsNullOrWhiteSpace(categoria)) consulta = consulta.Where(c => c.Categoria.ToUpper() == categoria.ToUpper());
        return consulta.OrderBy(c => c.Nome).ThenBy(c => c.Id).Select(ComercioViewModel.Projecao).PaginarAsync(p);
    }

    /// <summary>Tira o valor do saldo; o saldo nunca fica negativo.</summary>
    internal static void Debitar(Usuario usuario, decimal valor)
    {
        if (usuario.SaldoEcoMoedas < valor) throw new RegraNegocioException("Saldo insuficiente");
        usuario.SaldoEcoMoedas -= valor;
    }

    internal static decimal Moedas(decimal kg, decimal moedasPorKg, bool atelie)
    {
        var moedas = kg * moedasPorKg;
        if (atelie) moedas *= 1 + BonusAteliePercentual / 100m;
        return Math.Round(moedas, 2, MidpointRounding.AwayFromZero);
    }

    private async Task<Usuario> UsuarioComLockAsync(string username) =>
        (await db.Usuarios.FromSql($"SELECT * FROM USUARIO WHERE UPPER(USERNAME) = UPPER({username}) FOR UPDATE").ToListAsync())
        .FirstOrDefault() ?? throw new NaoEncontradoException("Usuario nao encontrado");
}
