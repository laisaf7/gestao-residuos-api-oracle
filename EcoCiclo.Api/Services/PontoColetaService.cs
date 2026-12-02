using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

public class PontoColetaService(AppDbContext db, ViaCepService viaCep)
{
    public Task<PaginaViewModel<PontoColetaViewModel>> ListarAsync(StatusPonto? status, long? idTipoResiduo, PaginacaoQuery p)
    {
        var consulta = db.PontosColeta.AsNoTracking();
        if (status.HasValue) consulta = consulta.Where(x => x.Status == status.Value);
        if (idTipoResiduo.HasValue) consulta = consulta.Where(x => x.TipoResiduoId == idTipoResiduo.Value);
        return consulta.OrderBy(x => x.Id).Select(PontoColetaViewModel.Projecao).PaginarAsync(p);
    }

    public async Task<PontoColetaViewModel> BuscarAsync(long id) =>
        await db.PontosColeta.AsNoTracking().Where(x => x.Id == id).Select(PontoColetaViewModel.Projecao).FirstOrDefaultAsync()
        ?? throw NaoEncontrado(id);

    public async Task<PontoColetaViewModel> CriarAsync(PontoColetaRequest r)
    {
        var ponto = new PontoColeta
        {
            QuantidadeAtualKg = 0,
            PercentualOcupacao = 0,
            Status = StatusPonto.DISPONIVEL,
            Ativo = true,
            DataInstalacao = DateTime.Today,
        };
        await PreencherAsync(ponto, r);
        ponto.LimiteAlertaPercentual = r.LimiteAlertaPercentual ?? 80;
        db.PontosColeta.Add(ponto);
        await db.SaveChangesAsync();
        return await BuscarAsync(ponto.Id);
    }

    public async Task<PontoColetaViewModel> AtualizarAsync(long id, PontoColetaRequest r)
    {
        var ponto = await db.PontosColeta.FindAsync(id) ?? throw NaoEncontrado(id);
        await PreencherAsync(ponto, r);
        if (r.LimiteAlertaPercentual.HasValue) ponto.LimiteAlertaPercentual = r.LimiteAlertaPercentual.Value;
        await db.SaveChangesAsync();
        return await BuscarAsync(id);
    }

    /// <summary>Falha com 409 se o ponto ja tiver descartes ou coletas (FK sem cascata).</summary>
    public async Task ExcluirAsync(long id)
    {
        var ponto = await db.PontosColeta.FindAsync(id) ?? throw NaoEncontrado(id);
        db.PontosColeta.Remove(ponto);
        await db.SaveChangesAsync();
    }

    private async Task PreencherAsync(PontoColeta p, PontoColetaRequest r)
    {
        var idTipo = r.IdTipoResiduo!.Value;
        if (!await db.TiposResiduo.AnyAsync(t => t.Id == idTipo))
            throw new NaoEncontradoException($"Tipo de residuo nao encontrado com id {idTipo}");

        p.TipoResiduoId = idTipo;
        p.Nome = r.Nome;
        p.Descricao = r.Descricao;
        p.Endereco = r.Endereco;
        p.Bairro = r.Bairro;
        p.Cidade = r.Cidade;
        p.Estado = r.Estado;
        p.Cep = r.Cep;
        p.Latitude = r.Latitude;
        p.Longitude = r.Longitude;
        p.CapacidadeKg = r.CapacidadeKg!.Value;

        // So o CEP informado: completa pelo ViaCEP o que faltar, sem sobrescrever o que veio na requisicao
        if (r.Cep != null && (p.Endereco == null || p.Bairro == null || p.Cidade == null || p.Estado == null)
            && await viaCep.BuscarAsync(r.Cep) is { } e)
        {
            p.Endereco ??= e.Logradouro;
            p.Bairro ??= e.Bairro;
            p.Cidade ??= e.Cidade;
            p.Estado ??= e.Uf;
        }
    }

    internal static NaoEncontradoException NaoEncontrado(long id) => new($"Ponto de coleta nao encontrado com id {id}");
}
