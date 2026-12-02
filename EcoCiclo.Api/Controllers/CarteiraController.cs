using EcoCiclo.Api.Models;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCiclo.Api.Controllers;

/// <summary>Carteira de EcoMoedas: o cidadao entrega residuo, le o QR Code e gasta no comercio do bairro.</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public class CarteiraController(CarteiraService service) : ControllerBase
{
    // O username vem do token (claim "sub"), nunca do corpo da requisicao
    private string Username => User.Identity!.Name!;

    /// <summary>Saldo, kg desviados do aterro e as 20 ultimas transacoes de quem esta logado.</summary>
    [HttpGet("carteira")]
    public Task<CarteiraViewModel> Consultar() => service.ConsultarAsync(Username);

    /// <summary>Extrato completo de quem esta logado, da transacao mais recente para a mais antiga.</summary>
    [HttpGet("carteira/transacoes")]
    public Task<PaginaViewModel<TransacaoViewModel>> ListarTransacoes([FromQuery] PaginacaoQuery paginacao) =>
        service.ListarTransacoesAsync(Username, paginacao);

    /// <summary>Le o QR Code da entrega e credita as EcoMoedas.</summary>
    [HttpPost("carteira/resgates")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ResgateViewModel>> Resgatar(ResgateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await service.ResgatarAsync(Username, request.Codigo));

    /// <summary>Paga um comercio parceiro (TRANSFERENCIA) ou gera um voucher (VOUCHER).</summary>
    [HttpPost("carteira/pagamentos")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransacaoViewModel>> Pagar(PagamentoRequest request) =>
        StatusCode(StatusCodes.Status201Created, await service.PagarAsync(Username, request));

    /// <summary>Gera o QR Code da pesagem. ADMIN em qualquer ponto; ARTESAO so no proprio atelie.</summary>
    [HttpPost("entregas-qr")]
    [Authorize(Roles = $"{Perfis.Admin},{Perfis.Artesao}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EntregaQrViewModel>> GerarQr(EntregaQrRequest request) =>
        StatusCode(StatusCodes.Status201Created,
            await service.GerarQrAsync(request, User.IsInRole(Perfis.Artesao) ? Username : null));

    /// <summary>Comercios parceiros ativos que aceitam EcoMoedas.</summary>
    [HttpGet("comercios")]
    public Task<PaginaViewModel<ComercioViewModel>> ListarComercios([FromQuery] string? categoria, [FromQuery] PaginacaoQuery paginacao) =>
        service.ListarComerciosAsync(categoria, paginacao);
}
