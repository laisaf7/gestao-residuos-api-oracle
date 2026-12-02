using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

public class TipoResiduoService(AppDbContext db)
{
    public Task<PaginaViewModel<TipoResiduoViewModel>> ListarAsync(PaginacaoQuery p) =>
        db.TiposResiduo.AsNoTracking().OrderBy(t => t.Id).Select(TipoResiduoViewModel.Projecao).PaginarAsync(p);

    public async Task<TipoResiduoViewModel> BuscarAsync(long id) =>
        await db.TiposResiduo.AsNoTracking().Where(t => t.Id == id).Select(TipoResiduoViewModel.Projecao).FirstOrDefaultAsync()
        ?? throw NaoEncontrado(id);

    public async Task<TipoResiduoViewModel> CriarAsync(TipoResiduoRequest r)
    {
        if (await db.TiposResiduo.AnyAsync(t => t.Nome.ToUpper() == r.Nome.ToUpper()))
            throw new RegraNegocioException($"Ja existe um tipo de residuo cadastrado com o nome '{r.Nome}'");

        var tipo = new TipoResiduo();
        Preencher(tipo, r);
        db.TiposResiduo.Add(tipo);
        await db.SaveChangesAsync();
        return await BuscarAsync(tipo.Id);
    }

    public async Task<TipoResiduoViewModel> AtualizarAsync(long id, TipoResiduoRequest r)
    {
        var tipo = await db.TiposResiduo.FindAsync(id) ?? throw NaoEncontrado(id);
        Preencher(tipo, r);
        await db.SaveChangesAsync();
        return await BuscarAsync(id);
    }

    public async Task ExcluirAsync(long id)
    {
        var tipo = await db.TiposResiduo.FindAsync(id) ?? throw NaoEncontrado(id);
        db.TiposResiduo.Remove(tipo);
        await db.SaveChangesAsync();
    }

    private static void Preencher(TipoResiduo t, TipoResiduoRequest r)
    {
        t.Nome = r.Nome;
        t.Categoria = r.Categoria;
        t.CorIdentificacao = r.CorIdentificacao;
        t.DestinacaoCorreta = r.DestinacaoCorreta;
        t.ImpactoAmbiental = r.ImpactoAmbiental;
        if (r.Ativo.HasValue) t.Ativo = r.Ativo.Value;
    }

    private static NaoEncontradoException NaoEncontrado(long id) => new($"Tipo de residuo nao encontrado com id {id}");
}
