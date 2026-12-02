using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Tests;

public class RegrasNegocioTests
{
    [Theory]
    [InlineData(0, 5, 50, StatusPonto.DISPONIVEL, false)]
    [InlineData(70, 1, 80, StatusPonto.ALERTA, true)]   // cruzou 80% agora
    [InlineData(85, 1, 95, StatusPonto.ALERTA, false)]  // ja estava acima do limite
    [InlineData(90, 2, 110, StatusPonto.CHEIO, false)]
    public void AtualizarOcupacao_calcula_percentual_status_e_limite(
        decimal percentualAntes, decimal kg, decimal percentualEsperado, StatusPonto statusEsperado, bool cruzaLimite)
    {
        var ponto = new PontoColeta { CapacidadeKg = 10, QuantidadeAtualKg = percentualAntes / 10, PercentualOcupacao = percentualAntes };

        DescarteService.AtualizarOcupacao(ponto, kg, out var cruzou);

        Assert.Equal(percentualEsperado, ponto.PercentualOcupacao);
        Assert.Equal(statusEsperado, ponto.Status);
        Assert.Equal(cruzaLimite, cruzou);
    }

    [Theory]
    [InlineData(3, 2, false, 6)]
    [InlineData(3, 2, true, 9)]          // atelie: +50%
    [InlineData(0.333, 1, false, 0.33)]  // arredonda em 2 casas
    public void Moedas_aplica_bonus_do_atelie(decimal kg, decimal moedasPorKg, bool atelie, decimal esperado) =>
        Assert.Equal(esperado, CarteiraService.Moedas(kg, moedasPorKg, atelie));

    [Theory]
    [InlineData(10, 10, 0)]   // gasta o saldo todo
    [InlineData(10, 4, 6)]
    public void Debitar_desconta_do_saldo(decimal saldo, decimal valor, decimal esperado)
    {
        var usuario = new Usuario { SaldoEcoMoedas = saldo };

        CarteiraService.Debitar(usuario, valor);

        Assert.Equal(esperado, usuario.SaldoEcoMoedas);
    }

    [Fact]
    public void Debitar_com_saldo_insuficiente_e_bloqueado_e_nao_altera_o_saldo()
    {
        var usuario = new Usuario { SaldoEcoMoedas = 10 };

        var erro = Assert.Throws<RegraNegocioException>(() => CarteiraService.Debitar(usuario, 10.01m));

        Assert.Equal("Saldo insuficiente", erro.Message);
        Assert.Equal(10, usuario.SaldoEcoMoedas);
    }

    [Fact]
    public async Task Registrar_descarte_que_passa_do_limite_abre_coleta_e_notifica()
    {
        await using var db = NovoBanco();
        var tipo = new TipoResiduo { Nome = "VIDRO", Categoria = "RECICLAVEL", DestinacaoCorreta = "Coleta de vidro" };
        var ponto = new PontoColeta { Nome = "Ponto", TipoResiduo = tipo, CapacidadeKg = 10 };
        db.AddRange(tipo, ponto);
        await db.SaveChangesAsync();

        var r = await new DescarteService(db).RegistrarAsync(
            new DescarteRequest { IdPontoColeta = ponto.Id, IdTipoResiduo = tipo.Id, QuantidadeKg = 9 });

        Assert.True(r.DescarteCorreto);
        Assert.Equal(StatusPonto.ALERTA, ponto.Status);
        var coleta = Assert.Single(db.Coletas);
        Assert.Equal(StatusColeta.SOLICITADA, coleta.Status);
        Assert.Contains(db.Notificacoes, n => n.Tipo == "LIMITE_COLETA");
    }

    [Fact]
    public async Task Registrar_descarte_do_residuo_errado_nao_ocupa_o_ponto()
    {
        await using var db = NovoBanco();
        var vidro = new TipoResiduo { Nome = "VIDRO", Categoria = "R", DestinacaoCorreta = "Coleta de vidro" };
        var papel = new TipoResiduo { Nome = "PAPEL", Categoria = "R", DestinacaoCorreta = "Coleta de papel" };
        var ponto = new PontoColeta { Nome = "Ponto", TipoResiduo = vidro, CapacidadeKg = 10 };
        db.AddRange(vidro, papel, ponto);
        await db.SaveChangesAsync();

        var r = await new DescarteService(db).RegistrarAsync(
            new DescarteRequest { IdPontoColeta = ponto.Id, IdTipoResiduo = papel.Id, QuantidadeKg = 9 });

        Assert.False(r.DescarteCorreto);
        Assert.Equal(0, ponto.QuantidadeAtualKg);
        Assert.Contains(db.Notificacoes, n => n.Tipo == "DESTINACAO_INCORRETA");
    }

    [Fact]
    public async Task Registrar_descarte_em_ponto_inativo_e_bloqueado()
    {
        await using var db = NovoBanco();
        var tipo = new TipoResiduo { Nome = "VIDRO", Categoria = "R", DestinacaoCorreta = "x" };
        var ponto = new PontoColeta { Nome = "Ponto", TipoResiduo = tipo, CapacidadeKg = 10, Ativo = false };
        db.AddRange(tipo, ponto);
        await db.SaveChangesAsync();

        await Assert.ThrowsAsync<RegraNegocioException>(() => new DescarteService(db).RegistrarAsync(
            new DescarteRequest { IdPontoColeta = ponto.Id, IdTipoResiduo = tipo.Id, QuantidadeKg = 1 }));
    }

    [Fact]
    public async Task Concluir_coleta_registra_o_peso_e_zera_o_ponto()
    {
        await using var db = NovoBanco();
        var tipo = new TipoResiduo { Nome = "VIDRO", Categoria = "R", DestinacaoCorreta = "x" };
        var ponto = new PontoColeta { Nome = "Ponto", TipoResiduo = tipo, CapacidadeKg = 10 };
        db.AddRange(tipo, ponto);
        await db.SaveChangesAsync();
        await new DescarteService(db).RegistrarAsync(
            new DescarteRequest { IdPontoColeta = ponto.Id, IdTipoResiduo = tipo.Id, QuantidadeKg = 9 });
        var coleta = Assert.Single(db.Coletas);

        var r = await new ColetaService(db).AtualizarAsync(coleta.Id, new ColetaUpdateRequest { Status = StatusColeta.CONCLUIDA });

        Assert.Equal(StatusColeta.CONCLUIDA, r.Status);
        Assert.Equal(9, r.QuantidadeColetadaKg);
        Assert.Equal(0, ponto.QuantidadeAtualKg);
        Assert.Equal(StatusPonto.DISPONIVEL, ponto.Status);
        Assert.Contains(db.Notificacoes, n => n.Tipo == "COLETA_CONCLUIDA");
    }

    [Fact]
    public async Task Indicadores_filtram_descartes_e_coletas_pelo_periodo()
    {
        await using var db = NovoBanco();
        var tipo = new TipoResiduo { Nome = "VIDRO", Categoria = "R", DestinacaoCorreta = "x" };
        var ponto = new PontoColeta { Nome = "Ponto", TipoResiduo = tipo, CapacidadeKg = 10, Status = StatusPonto.ALERTA };
        db.AddRange(tipo, ponto,
            new Descarte { PontoColeta = ponto, TipoResiduo = tipo, DataDescarte = new(2026, 1, 10), QuantidadeKg = 4, DescarteCorreto = true },
            new Descarte { PontoColeta = ponto, TipoResiduo = tipo, DataDescarte = new(2026, 1, 31), QuantidadeKg = 1, DescarteCorreto = false },
            new Descarte { PontoColeta = ponto, TipoResiduo = tipo, DataDescarte = new(2026, 2, 1), QuantidadeKg = 7, DescarteCorreto = true },
            new Coleta { PontoColeta = ponto, DataSolicitacao = new(2026, 1, 15), Status = StatusColeta.AGENDADA },
            new Coleta { PontoColeta = ponto, DataSolicitacao = new(2026, 3, 1), Status = StatusColeta.SOLICITADA });
        await db.SaveChangesAsync();

        var r = await new IndicadorService(db).GerarAsync(new(2026, 1, 1), new(2026, 1, 31));

        Assert.Equal(2, r.TotalDescartes);            // 31/01 entra, 01/02 nao
        Assert.Equal(4, r.TotalRecicladoKgAcumulado);
        Assert.Equal(50, r.TaxaDescarteCorretoPercentual);
        Assert.Equal(1, r.ColetasAbertas);
        Assert.Equal(1, r.PontosEmAlerta);             // estado atual, sem filtro
        await Assert.ThrowsAsync<RegraNegocioException>(() => new IndicadorService(db).GerarAsync(new(2026, 2, 1), new(2026, 1, 1)));
    }

    // Banco em memoria: testa as regras sem depender do Oracle
    private static AppDbContext NovoBanco() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
