using ErpClinica.Application.Common.Interfaces;
using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using ErpClinica.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Application.Financeiro.Lancamentos.Queries.ListarLancamentos;

public class ListarLancamentosQueryHandler(IApplicationDbContext context)
    : IRequestHandler<ListarLancamentosQuery, List<LancamentoDto>>
{
    public async Task<List<LancamentoDto>> Handle(ListarLancamentosQuery request, CancellationToken cancellationToken)
    {
        var query = context.Lancamentos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<StatusLancamento>(request.Status, ignoreCase: true, out var status))
        {
            query = query.Where(l => l.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Tipo) &&
            Enum.TryParse<TipoLancamento>(request.Tipo, ignoreCase: true, out var tipo))
        {
            query = query.Where(l => l.Tipo == tipo);
        }

        if (request.PacienteId is not null)
        {
            query = query.Where(l => l.PacienteId == request.PacienteId);
        }

        return await query
            .OrderByDescending(l => l.DataVencimento)
            .Select(l => new LancamentoDto
            {
                Id = l.Id,
                Descricao = l.Descricao,
                Valor = l.Valor,
                Tipo = l.Tipo.ToString(),
                Status = l.Status.ToString(),
                DataVencimento = l.DataVencimento,
                DataPagamento = l.DataPagamento,
                PacienteId = l.PacienteId,
                AgendamentoId = l.AgendamentoId
            })
            .ToListAsync(cancellationToken);
    }
}