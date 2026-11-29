using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Materiais reciclaveis controlados pelo sistema e quantas EcoMoedas rendem por kg.</summary>
[ApiController]
[Route("api/tipos-residuo")]
[Produces("application/json")]
public class TiposResiduoController(TipoResiduoService service) : ControllerBase
{
    [HttpGet]
    public Task<PaginaViewModel<TipoResiduoViewModel>> Listar([FromQuery] PaginacaoQuery paginacao) => service.ListarAsync(paginacao);

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<TipoResiduoViewModel> Buscar(long id) => service.BuscarAsync(id);

    [HttpPost]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TipoResiduoViewModel>> Criar(TipoResiduoRequest request)
    {
        var criado = await service.CriarAsync(request);
        return CreatedAtAction(nameof(Buscar), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Perfis.Admin)]
    public Task<TipoResiduoViewModel> Atualizar(long id, TipoResiduoRequest request) => service.AtualizarAsync(id, request);

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(long id)
    {
        await service.ExcluirAsync(id);
        return NoContent();
    }
}
