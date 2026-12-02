using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Alertas automaticos: descarte incorreto, limite de coleta e conclusao de ciclo.</summary>
[ApiController]
[Route("api/notificacoes")]
[Produces("application/json")]
public class NotificacoesController(NotificacaoService service) : ControllerBase
{
    [HttpGet]
    public Task<PaginaViewModel<NotificacaoViewModel>> Listar([FromQuery] bool? naoLidas, [FromQuery] PaginacaoQuery paginacao) =>
        service.ListarAsync(naoLidas, paginacao);

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<NotificacaoViewModel> Buscar(long id) => service.BuscarAsync(id);

    [HttpPut("{id:long}/marcar-lida")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<NotificacaoViewModel> MarcarComoLida(long id) => service.MarcarComoLidaAsync(id);
}
