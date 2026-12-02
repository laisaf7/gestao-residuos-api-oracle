using EcoCiclo.Api.Data;
using EcoCiclo.Api.Models;
using EcoCiclo.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCiclo.Api.Services;

/// <summary>
/// Registro de descarte: valida o ponto, atualiza a ocupacao e abre coleta automatica.
/// Reproduz as triggers PL/SQL do projeto original (validar descarte, atualizar ponto, gerar coleta).
/// </summary>
public class DescarteService(AppDbContext db)
{
    public Task<PaginaViewModel<DescarteViewModel>> ListarAsync(PaginacaoQuery p) =>
        db.Descartes.AsNoTracking().OrderByDescending(d => d.Id).Select(DescarteViewModel.Projecao).PaginarAsync(p);

    public async Task<PaginaViewModel<DescarteViewModel>> HistoricoPorPontoAsync(long idPonto, PaginacaoQuery p)
    {
        if (!await db.PontosColeta.AnyAsync(x => x.Id == idPonto)) throw PontoColetaService.NaoEncontrado(idPonto);
        return await db.Descartes.AsNoTracking()
            .Where(d => d.PontoColetaId == idPonto)
            .OrderByDescending(d => d.DataDescarte).ThenByDescending(d => d.Id)
            .Select(DescarteViewModel.Projecao)
            .PaginarAsync(p);
    }

    public async Task<DescarteViewModel> BuscarAsync(long id) =>
        await db.Descartes.AsNoTracking().Where(d => d.Id == id).Select(DescarteViewModel.Projecao).FirstOrDefaultAsync()
        ?? throw new NaoEncontradoException($"Descarte nao encontrado com id {id}");

    /// <param name="idUsuario">Cidadao que leu o QR Code; nulo quando o operador registra direto.</param>
    public async Task<DescarteViewModel> RegistrarAsync(DescarteRequest r, long? idUsuario = null)
    {
        var ponto = await db.PontosColeta.Include(x => x.TipoResiduo).FirstOrDefaultAsync(x => x.Id == r.IdPontoColeta)
            ?? throw PontoColetaService.NaoEncontrado(r.IdPontoColeta!.Value);
        var tipo = await db.TiposResiduo.FindAsync(r.IdTipoResiduo)
            ?? throw new NaoEncontradoException($"Tipo de residuo nao encontrado com id {r.IdTipoResiduo}");

        if (!ponto.Ativo || ponto.Status == StatusPonto.INATIVO)
            throw new RegraNegocioException($"Nao e possivel registrar descarte: o ponto de coleta '{ponto.Nome}' esta inativo");

        var quantidade = r.QuantidadeKg!.Value;
        var correto = ponto.TipoResiduoId == tipo.Id;
        var descarte = new Descarte
        {
            PontoColeta = ponto,
            TipoResiduo = tipo,
            DataDescarte = DateTime.Today,
            QuantidadeKg = quantidade,
            Origem = r.Origem,
            UsuarioId = idUsuario,
            DescarteCorreto = correto,
            Observacao = correto ? null : $"Descarte incorreto. Destinacao correta para {tipo.Nome}: {tipo.DestinacaoCorreta}",
        };
        db.Descartes.Add(descarte);

        if (!correto)
        {
            db.Notificacoes.Add(new Notificacao
            {
                PontoColeta = ponto,
                Tipo = "DESTINACAO_INCORRETA",
                Titulo = "Descarte incorreto identificado",
                Mensagem = $"O residuo '{tipo.Nome}' foi descartado incorretamente no ponto '{ponto.Nome}'. {descarte.Observacao}",
                Prioridade = Prioridade.ALTA,
            });
        }
        else
        {
            AtualizarOcupacao(ponto, quantidade, out var cruzouLimite);
            // Atelie de artesao nao recebe caminhao: o proprio artesao usa o material
            if (cruzouLimite && ponto.ArtesaoId == null)
            {
                var coleta = new Coleta
                {
                    PontoColeta = ponto,
                    DataSolicitacao = DateTime.Today,
                    Status = StatusColeta.SOLICITADA,
                    Observacao = $"Coleta gerada automaticamente ao atingir {ponto.PercentualOcupacao}% de ocupacao",
                };
                db.Coletas.Add(coleta);
                db.Notificacoes.Add(new Notificacao
                {
                    PontoColeta = ponto,
                    Coleta = coleta,
                    Tipo = "LIMITE_COLETA",
                    Titulo = "Limite de ocupacao atingido",
                    Mensagem = $"O ponto '{ponto.Nome}' atingiu {ponto.PercentualOcupacao}% de ocupacao. Uma coleta foi solicitada automaticamente.",
                    Prioridade = Prioridade.ALTA,
                });
            }
        }

        await db.SaveChangesAsync();
        return new DescarteViewModel(descarte.Id, ponto.Id, ponto.Nome, tipo.Id, tipo.Nome,
            descarte.DataDescarte, descarte.QuantidadeKg, descarte.Origem, descarte.DescarteCorreto, descarte.Observacao);
    }

    /// <summary>Soma a quantidade, recalcula percentual e status. Informa se o limite de alerta foi cruzado agora.</summary>
    internal static void AtualizarOcupacao(PontoColeta ponto, decimal quantidadeKg, out bool cruzouLimite)
    {
        var anterior = ponto.PercentualOcupacao;
        ponto.QuantidadeAtualKg += quantidadeKg;
        ponto.PercentualOcupacao = Math.Round(ponto.QuantidadeAtualKg * 100 / ponto.CapacidadeKg, 2, MidpointRounding.AwayFromZero);
        ponto.Status = ponto.PercentualOcupacao >= 100 ? StatusPonto.CHEIO
            : ponto.PercentualOcupacao >= ponto.LimiteAlertaPercentual ? StatusPonto.ALERTA
            : StatusPonto.DISPONIVEL;
        cruzouLimite = anterior < ponto.LimiteAlertaPercentual && ponto.PercentualOcupacao >= ponto.LimiteAlertaPercentual;
    }
}
