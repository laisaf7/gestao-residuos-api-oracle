using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public record NotificacaoViewModel(
    long Id, long IdPontoColeta, string NomePontoColeta, long? IdColeta, string Tipo, string Titulo,
    string Mensagem, DateTime DataNotificacao, bool Lida, Prioridade Prioridade)
{
    public static readonly Expression<Func<Notificacao, NotificacaoViewModel>> Projecao = n => new(
        n.Id, n.PontoColetaId, n.PontoColeta.Nome, n.ColetaId, n.Tipo, n.Titulo,
        n.Mensagem, n.DataNotificacao, n.Lida, n.Prioridade);
}
