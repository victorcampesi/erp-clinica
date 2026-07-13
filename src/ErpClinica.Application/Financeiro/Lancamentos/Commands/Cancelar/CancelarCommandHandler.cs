using ErpClinica.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.Cancelar;

public class CancelarCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CancelarCommand>
{
    public async Task Handle(CancelarCommand request, CancellationToken cancellationToken)
    {
        var lancamento = await context.Lancamentos
            .FirstOrDefaultAsync(l => l.Id == request.LancamentoId, cancellationToken);

        if (lancamento is null)
        {
            throw new KeyNotFoundException($"Lançamento {request.LancamentoId} não encontrado.");
        }

        lancamento.Cancelar();

        await context.SaveChangesAsync(cancellationToken);
    }
}