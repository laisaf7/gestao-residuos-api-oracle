using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>Indicadores ESG calculados no banco (GROUP BY/COUNT/SUM), sem carregar os registros.</summary>
public class IndicadorService(AppDbContext db)
{
    /// <param name="de">Inicio do periodo (inclusive). Filtra descartes, coletas e notificacoes, nao o estado atual dos pontos.</param>
    /// <param name="ate">Fim do periodo (inclusive, o dia inteiro).</param>
    public async Task<IndicadoresViewModel> GerarAsync(DateTime? de = null, DateTime? ate = null)
    {
        if (de > ate) throw new RegraNegocioException("A data 'de' deve ser anterior ou igual a 'ate'");
        var inicio = de?.Date ?? DateTime.MinValue;
        var fim = ate?.Date.AddDays(1) ?? DateTime.MaxValue;

        // Estado atual dos pontos: uma consulta agrupada por status
        var pontos = await db.PontosColeta.GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Qtd = g.Count() }).ToListAsync();

        var descartes = await db.Descartes.Where(d => d.DataDescarte >= inicio && d.DataDescarte < fim)
            .GroupBy(d => d.DescarteCorreto)
            .Select(g => new { Correto = g.Key, Qtd = g.Count(), Kg = g.Sum(d => d.QuantidadeKg) }).ToListAsync();

        var coletas = await db.Coletas.Where(c => c.DataSolicitacao >= inicio && c.DataSolicitacao < fim)
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key, Qtd = g.Count() }).ToListAsync();

        int Pontos(StatusPonto s) => pontos.Where(x => x.Status == s).Sum(x => x.Qtd);
        int Coletas(params StatusColeta[] s) => coletas.Where(x => s.Contains(x.Status)).Sum(x => x.Qtd);

        var totalDescartes = descartes.Sum(x => x.Qtd);
        var corretos = descartes.Where(x => x.Correto).Sum(x => x.Qtd);
        var taxa = totalDescartes == 0 ? 0 : Math.Round(corretos * 100m / totalDescartes, 2, MidpointRounding.AwayFromZero);

        return new IndicadoresViewModel(
            TotalPontosColeta: pontos.Sum(x => x.Qtd),
            PontosDisponiveis: Pontos(StatusPonto.DISPONIVEL),
            PontosEmAlerta: Pontos(StatusPonto.ALERTA),
            PontosCheios: Pontos(StatusPonto.CHEIO),
            TotalDescartes: totalDescartes,
            DescartesCorretos: corretos,
            DescartesIncorretos: totalDescartes - corretos,
            TaxaDescarteCorretoPercentual: taxa,
            TotalRecicladoKgAcumulado: descartes.Where(x => x.Correto).Sum(x => x.Kg),
            ColetasSolicitadas: Coletas(StatusColeta.SOLICITADA),
            ColetasAbertas: Coletas(StatusColeta.SOLICITADA, StatusColeta.AGENDADA, StatusColeta.EM_ANDAMENTO),
            ColetasConcluidas: Coletas(StatusColeta.CONCLUIDA),
            NotificacoesNaoLidas: await db.Notificacoes.CountAsync(n => !n.Lida && n.DataNotificacao >= inicio && n.DataNotificacao < fim));
    }
}
