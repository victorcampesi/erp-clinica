using ErpClinica.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.MarcarPago;

public class MarcarLancamentoComoPagoCommandHandler(IApplicationDbContext context)
    : IRequestHandler<MarcarLancamentoPagoCommand>
{
    public async Task Handle(MarcarLancamentoPagoCommand request, CancellationToken cancellationToken)
    {
        var lancamento = await context.Lancamentos
            .FirstOrDefaultAsync(l => l.Id == request.LancamentoId, cancellationToken);

        if (lancamento is null)
        {
            throw new KeyNotFoundException($"Lançamento {request.LancamentoId} não encontrado.");
        }

        lancamento.MarcarComoPago(request.DataPagamento);

        await context.SaveChangesAsync(cancellationToken);
    }
}