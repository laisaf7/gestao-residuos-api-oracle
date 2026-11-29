namespace EcoCiclo.Api.ViewModels;

public record IndicadoresViewModel(
    int TotalPontosColeta, int PontosDisponiveis, int PontosEmAlerta, int PontosCheios,
    int TotalDescartes, int DescartesCorretos, int DescartesIncorretos,
    decimal TaxaDescarteCorretoPercentual, decimal TotalRecicladoKgAcumulado,
    int ColetasSolicitadas, int ColetasConcluidas, int NotificacoesNaoLidas);
