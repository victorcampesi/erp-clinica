using ErpClinica.Application.Common.Interfaces;
using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Application.Financeiro.Lancamentos.Queries.ObterLancamentoPorId;

public class ObterLancamentoPorIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<ObterLancamentoPorIdQuery, LancamentoDto>
{
    public async Task<LancamentoDto> Handle(ObterLancamentoPorIdQuery request, CancellationToken cancellationToken)
    {
        var lancamento = await context.Lancamentos
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == request.LancamentoId, cancellationToken);

        if (lancamento is null)
        {
            throw new KeyNotFoundException($"Lançamento {request.LancamentoId} não encontrado.");
        }

        return new LancamentoDto
        {
            Id = lancamento.Id,
            Descricao = lancamento.Descricao,
            Valor = lancamento.Valor,
            Tipo = lancamento.Tipo.ToString(),
            Status = lancamento.Status.ToString(),
            DataVencimento = lancamento.DataVencimento,
            DataPagamento = lancamento.DataPagamento,
            PacienteId = lancamento.PacienteId,
            AgendamentoId = lancamento.AgendamentoId
        };
    }
}