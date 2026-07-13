using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Queries.ListarLancamentos;

public record ListarLancamentosQuery(
    string? Status = null,
    string? Tipo = null,
    Guid? PacienteId = null
) : IRequest<List<LancamentoDto>>;