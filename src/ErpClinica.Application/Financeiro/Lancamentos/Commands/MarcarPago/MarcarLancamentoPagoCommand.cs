using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.MarcarPago;

public record MarcarLancamentoPagoCommand(Guid LancamentoId, DateOnly DataPagamento) : IRequest;