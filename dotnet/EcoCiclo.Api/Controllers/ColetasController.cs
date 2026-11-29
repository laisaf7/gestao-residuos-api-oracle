using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Agendamento, acompanhamento e conclusao das coletas de residuos.</summary>
[ApiController]
[Route("api/coletas")]
[Produces("application/json")]
public class ColetasController(ColetaService service) : ControllerBase
{
    [HttpGet]
    public Task<PaginaViewModel<ColetaViewModel>> Listar([FromQuery] StatusColeta? status, [FromQuery] PaginacaoQuery paginacao) =>
        service.ListarAsync(status, paginacao);

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ColetaViewModel> Buscar(long id) => service.BuscarAsync(id);

    [HttpPost]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ColetaViewModel>> Agendar(ColetaRequest request)
    {
        var criada = await service.AgendarAsync(request);
        return CreatedAtAction(nameof(Buscar), new { id = criada.Id }, criada);
    }

    /// <summary>Atualiza a coleta. Status CONCLUIDA registra o peso recolhido e esvazia o ponto.</summary>
    [HttpPut("{id:long}")]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<ColetaViewModel> Atualizar(long id, ColetaUpdateRequest request) => service.AtualizarAsync(id, request);

    /// <summary>Cancela a coleta (o registro continua no historico).</summary>
    [HttpDelete("{id:long}")]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancelar(long id)
    {
        await service.CancelarAsync(id);
        return NoContent();
    }
}
