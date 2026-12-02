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
    /// <summary>Periodo opcional (?de=2026-01-01&amp;ate=2026-12-31) para descartes, coletas e notificacoes.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IndicadoresViewModel> Gerar([FromQuery] DateTime? de, [FromQuery] DateTime? ate) => service.GerarAsync(de, ate);
}
