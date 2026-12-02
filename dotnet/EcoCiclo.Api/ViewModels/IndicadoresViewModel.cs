namespace EcoCiclo.Api.ViewModels;

/// <summary>ColetasAbertas = SOLICITADA + AGENDADA + EM_ANDAMENTO.</summary>
public record IndicadoresViewModel(
    int TotalPontosColeta, int PontosDisponiveis, int PontosEmAlerta, int PontosCheios,
    int TotalDescartes, int DescartesCorretos, int DescartesIncorretos,
    decimal TaxaDescarteCorretoPercentual, decimal TotalRecicladoKgAcumulado,
    int ColetasSolicitadas, int ColetasAbertas, int ColetasConcluidas, int NotificacoesNaoLidas);
