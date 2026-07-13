using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.Cancelar;

public record CancelarCommand(Guid LancamentoId) : IRequest; 