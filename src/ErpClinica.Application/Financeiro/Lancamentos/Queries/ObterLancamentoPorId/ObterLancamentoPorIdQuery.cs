using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Queries.ObterLancamentoPorId;

public record ObterLancamentoPorIdQuery(Guid LancamentoId) : IRequest<LancamentoDto>;