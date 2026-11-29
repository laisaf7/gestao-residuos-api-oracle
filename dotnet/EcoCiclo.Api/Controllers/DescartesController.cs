using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Registro e rastreamento do descarte de residuos nos pontos de coleta.</summary>
[ApiController]
[Route("api/descartes")]
[Produces("application/json")]
public class DescartesController(DescarteService service) : ControllerBase
{
    [HttpGet]
    public Task<PaginaViewModel<DescarteViewModel>> Listar([FromQuery] PaginacaoQuery paginacao) => service.ListarAsync(paginacao);

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<DescarteViewModel> Buscar(long id) => service.BuscarAsync(id);

    /// <summary>
    /// Registra o descarte. Residuo errado para o ponto gera notificacao; residuo certo soma na
    /// ocupacao e, ao passar do limite de alerta, abre uma coleta automaticamente.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DescarteViewModel>> Registrar(DescarteRequest request)
    {
        var criado = await service.RegistrarAsync(request);
        return CreatedAtAction(nameof(Buscar), new { id = criado.Id }, criado);
    }
}
