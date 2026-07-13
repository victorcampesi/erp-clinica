using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.CriarLancamento;

public record CriarLancamentoCommand(
    string Descricao,
    decimal Valor,
    string Tipo,
    DateOnly DataVencimento,
    Guid? PacienteId,
    Guid? AgendamentoId
) : IRequest<LancamentoDto>;