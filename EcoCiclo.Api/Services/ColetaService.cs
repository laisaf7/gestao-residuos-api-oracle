using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>Ciclo de vida da coleta. Concluir reproduz a trigger de finalizacao do projeto original.</summary>
public class ColetaService(AppDbContext db)
{
    public Task<PaginaViewModel<ColetaViewModel>> ListarAsync(StatusColeta? status, PaginacaoQuery p)
    {
        var consulta = db.Coletas.AsNoTracking();
        if (status.HasValue) consulta = consulta.Where(c => c.Status == status.Value);
        return consulta.OrderByDescending(c => c.Id).Select(ColetaViewModel.Projecao).PaginarAsync(p);
    }

    public async Task<ColetaViewModel> BuscarAsync(long id) =>
        await db.Coletas.AsNoTracking().Where(c => c.Id == id).Select(ColetaViewModel.Projecao).FirstOrDefaultAsync()
        ?? throw NaoEncontrada(id);

    public async Task<ColetaViewModel> AgendarAsync(ColetaRequest r)
    {
        var idPonto = r.IdPontoColeta!.Value;
        if (!await db.PontosColeta.AnyAsync(x => x.Id == idPonto)) throw PontoColetaService.NaoEncontrado(idPonto);

        var coleta = new Coleta
        {
            PontoColetaId = idPonto,
            DataSolicitacao = DateTime.Today,
            DataAgendada = r.DataAgendada?.Date,
            Status = r.DataAgendada.HasValue ? StatusColeta.AGENDADA : StatusColeta.SOLICITADA,
            DestinoFinal = r.DestinoFinal,
            Observacao = r.Observacao,
        };
        db.Coletas.Add(coleta);
        await db.SaveChangesAsync();
        return await BuscarAsync(coleta.Id);
    }

    public async Task<ColetaViewModel> AtualizarAsync(long id, ColetaUpdateRequest r)
    {
        var coleta = await db.Coletas.Include(c => c.PontoColeta).FirstOrDefaultAsync(c => c.Id == id) ?? throw NaoEncontrada(id);
        if (coleta.Status is StatusColeta.CONCLUIDA or StatusColeta.CANCELADA)
            throw new RegraNegocioException($"Nao e possivel atualizar uma coleta que ja esta {coleta.Status}");

        if (r.DataAgendada.HasValue) coleta.DataAgendada = r.DataAgendada.Value.Date;
        if (r.DestinoFinal != null) coleta.DestinoFinal = r.DestinoFinal;
        if (r.Observacao != null) coleta.Observacao = r.Observacao;

        if (r.Status.HasValue && r.Status != coleta.Status)
        {
            if (r.Status == StatusColeta.CONCLUIDA) Concluir(coleta);
            else coleta.Status = r.Status.Value;
        }

        await db.SaveChangesAsync();
        return await BuscarAsync(id);
    }

    /// <summary>Cancela sem apagar, para manter o historico.</summary>
    public async Task CancelarAsync(long id)
    {
        var coleta = await db.Coletas.FindAsync(id) ?? throw NaoEncontrada(id);
        if (coleta.Status == StatusColeta.CONCLUIDA)
            throw new RegraNegocioException("Nao e possivel cancelar uma coleta ja concluida");
        coleta.Status = StatusColeta.CANCELADA;
        await db.SaveChangesAsync();
    }

    /// <summary>Registra o que foi recolhido, esvazia o ponto e avisa que ele esta pronto para um novo ciclo.</summary>
    private void Concluir(Coleta coleta)
    {
        var ponto = coleta.PontoColeta;
        coleta.Status = StatusColeta.CONCLUIDA;
        coleta.DataColeta = DateTime.Today;
        coleta.QuantidadeColetadaKg = ponto.QuantidadeAtualKg;

        ponto.QuantidadeAtualKg = 0;
        ponto.PercentualOcupacao = 0;
        ponto.Status = StatusPonto.DISPONIVEL;
        ponto.DataUltimaColeta = DateTime.Today;

        db.Notificacoes.Add(new Notificacao
        {
            PontoColeta = ponto,
            Coleta = coleta,
            Tipo = "COLETA_CONCLUIDA",
            Titulo = "Coleta concluida",
            Mensagem = $"A coleta do ponto '{ponto.Nome}' foi concluida e o ponto esta pronto para um novo ciclo.",
            Prioridade = Prioridade.MEDIA,
        });
    }

    private static NaoEncontradoException NaoEncontrada(long id) => new($"Coleta nao encontrada com id {id}");
}
