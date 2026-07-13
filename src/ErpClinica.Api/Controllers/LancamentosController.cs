using ErpClinica.Application.Financeiro.Lancamentos.Commands.Cancelar;
using ErpClinica.Application.Financeiro.Lancamentos.Commands.CriarLancamento;
using ErpClinica.Application.Financeiro.Lancamentos.Commands.MarcarPago;
using ErpClinica.Application.Financeiro.Lancamentos.Queries.ListarLancamentos;
using ErpClinica.Application.Financeiro.Lancamentos.Queries.ObterLancamentoPorId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ErpClinica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LancamentosController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarLancamentoCommand command,
        CancellationToken cancellationToken)
    {
        var lancamento = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = lancamento.Id }, lancamento);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var lancamento = await mediator.Send(new ObterLancamentoPorIdQuery(id), cancellationToken);
        return Ok(lancamento);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] string? status,
        [FromQuery] string? tipo,
        [FromQuery] Guid? pacienteId,
        CancellationToken cancellationToken)
    {
        var lancamentos = await mediator.Send(
            new ListarLancamentosQuery(status, tipo, pacienteId),
            cancellationToken);

        return Ok(lancamentos);
    }

    [HttpPatch("{id:guid}/marcar-como-pago")]
    public async Task<IActionResult> MarcarComoPago(
        Guid id,
        [FromBody] MarcarComoPagoRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new MarcarLancamentoPagoCommand(id, request.DataPagamento), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new CancelarCommand(id), cancellationToken);
        return NoContent();
    }
}

public record MarcarComoPagoRequest(DateOnly DataPagamento);