using System.Linq.Expressions;
using EcoCiclo.Api.Models;

namespace EcoCiclo.Api.ViewModels;

public class ColetaRequest
{
    public long? IdPontoColeta { get; set; }

    public DateTime? DataAgendada { get; set; }
    public string? DestinoFinal { get; set; }
    public string? Observacao { get; set; }
}

/// <summary>Campos nulos ficam como estao. Status CONCLUIDA esvazia o ponto.</summary>
public class ColetaUpdateRequest
{
    public DateTime? DataAgendada { get; set; }
    public StatusColeta? Status { get; set; }
    public string? DestinoFinal { get; set; }
    public string? Observacao { get; set; }
}

public record ColetaViewModel(
    long Id, long IdPontoColeta, string NomePontoColeta, DateTime DataSolicitacao, DateTime? DataAgendada,
    DateTime? DataColeta, decimal? QuantidadeColetadaKg, StatusColeta Status, string? DestinoFinal, string? Observacao)
{
    public static readonly Expression<Func<Coleta, ColetaViewModel>> Projecao = c => new(
        c.Id, c.PontoColetaId, c.PontoColeta.Nome, c.DataSolicitacao, c.DataAgendada,
        c.DataColeta, c.QuantidadeColetadaKg, c.Status, c.DestinoFinal, c.Observacao);
}
