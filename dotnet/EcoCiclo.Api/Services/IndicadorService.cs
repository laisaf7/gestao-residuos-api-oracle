using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>Indicadores ESG calculados no banco (COUNT/SUM), sem carregar os registros.</summary>
public class IndicadorService(AppDbContext db)
{
    public async Task<IndicadoresViewModel> GerarAsync()
    {
        var totalDescartes = await db.Descartes.CountAsync();
        var corretos = await db.Descartes.CountAsync(d => d.DescarteCorreto);
        var taxa = totalDescartes == 0 ? 0 : Math.Round(corretos * 100m / totalDescartes, 2, MidpointRounding.AwayFromZero);

        return new IndicadoresViewModel(
            TotalPontosColeta: await db.PontosColeta.CountAsync(),
            PontosDisponiveis: await db.PontosColeta.CountAsync(p => p.Status == StatusPonto.DISPONIVEL),
            PontosEmAlerta: await db.PontosColeta.CountAsync(p => p.Status == StatusPonto.ALERTA),
            PontosCheios: await db.PontosColeta.CountAsync(p => p.Status == StatusPonto.CHEIO),
            TotalDescartes: totalDescartes,
            DescartesCorretos: corretos,
            DescartesIncorretos: totalDescartes - corretos,
            TaxaDescarteCorretoPercentual: taxa,
            TotalRecicladoKgAcumulado: await db.Descartes.Where(d => d.DescarteCorreto).SumAsync(d => (decimal?)d.QuantidadeKg) ?? 0,
            ColetasSolicitadas: await db.Coletas.CountAsync(c => c.Status == StatusColeta.SOLICITADA),
            ColetasConcluidas: await db.Coletas.CountAsync(c => c.Status == StatusColeta.CONCLUIDA),
            NotificacoesNaoLidas: await db.Notificacoes.CountAsync(n => !n.Lida));
    }
}
