using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Locais de recebimento de residuos e monitoramento da ocupacao.</summary>
[ApiController]
[Route("api/pontos-coleta")]
[Produces("application/json")]
public class PontosColetaController(PontoColetaService service, DescarteService descartes) : ControllerBase
{
    /// <param name="status">Filtra pelo status (ex.: ALERTA para ver os pontos quase cheios).</param>
    /// <param name="idTipoResiduo">Filtra pelo tipo de residuo que o ponto recebe.</param>
    [HttpGet]
    public Task<PaginaViewModel<PontoColetaViewModel>> Listar([FromQuery] StatusPonto? status, [FromQuery] long? idTipoResiduo,
        [FromQuery] PaginacaoQuery paginacao) =>
        service.ListarAsync(status, idTipoResiduo, paginacao);

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<PontoColetaViewModel> Buscar(long id) => service.BuscarAsync(id);

    /// <summary>Descartes do ponto, do mais recente para o mais antigo.</summary>
    [HttpGet("{id:long}/historico-descartes")]
    public Task<PaginaViewModel<DescarteViewModel>> HistoricoDescartes(long id, [FromQuery] PaginacaoQuery paginacao) =>
        descartes.HistoricoPorPontoAsync(id, paginacao);

    [HttpPost]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<PontoColetaViewModel>> Criar(PontoColetaRequest request)
    {
        var criado = await service.CriarAsync(request);
        return CreatedAtAction(nameof(Buscar), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Perfis.Admin)]
    public Task<PontoColetaViewModel> Atualizar(long id, PontoColetaRequest request) => service.AtualizarAsync(id, request);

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
