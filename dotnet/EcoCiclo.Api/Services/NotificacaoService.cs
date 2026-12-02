using EcoCiclo.Api.Data;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>Leitura dos alertas gerados pelo DescarteService e pelo ColetaService.</summary>
public class NotificacaoService(AppDbContext db)
{
    public Task<PaginaViewModel<NotificacaoViewModel>> ListarAsync(bool? naoLidas, PaginacaoQuery p)
    {
        var consulta = db.Notificacoes.AsNoTracking();
        if (naoLidas == true) consulta = consulta.Where(n => !n.Lida);
        return consulta.OrderByDescending(n => n.Id).Select(NotificacaoViewModel.Projecao).PaginarAsync(p);
    }

    public async Task<NotificacaoViewModel> BuscarAsync(long id) =>
        await db.Notificacoes.AsNoTracking().Where(n => n.Id == id).Select(NotificacaoViewModel.Projecao).FirstOrDefaultAsync()
        ?? throw NaoEncontrada(id);

    public async Task<NotificacaoViewModel> MarcarComoLidaAsync(long id)
    {
        var notificacao = await db.Notificacoes.FindAsync(id) ?? throw NaoEncontrada(id);
        notificacao.Lida = true;
        await db.SaveChangesAsync();
        return await BuscarAsync(id);
    }

    private static NaoEncontradoException NaoEncontrada(long id) => new($"Notificacao nao encontrada com id {id}");
}
