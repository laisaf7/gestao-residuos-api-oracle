using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Indicadores ESG consolidados da gestao de residuos.</summary>
[ApiController]
[Route("api/indicadores-sustentabilidade")]
[Produces("application/json")]
public class IndicadoresController(IndicadorService service) : ControllerBase
{
    [HttpGet]
    public Task<IndicadoresViewModel> Gerar() => service.GerarAsync();
}
