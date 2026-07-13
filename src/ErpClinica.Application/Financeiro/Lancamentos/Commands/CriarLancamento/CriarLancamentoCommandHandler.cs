using ErpClinica.Application.Common.Interfaces;
using ErpClinica.Application.Financeiro.Lancamentos.DTOs;
using ErpClinica.Domain.Entities;
using ErpClinica.Domain.Enums;
using MediatR;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.CriarLancamento;

public class CriarLancamentoCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CriarLancamentoCommand, LancamentoDto>
{
    public async Task<LancamentoDto> Handle(CriarLancamentoCommand request, CancellationToken cancellationToken)
    {
        var tipo = Enum.Parse<TipoLancamento>(request.Tipo, ignoreCase: true);

        var lancamento = new Lancamento(
            request.Descricao,
            request.Valor,
            tipo,
            request.DataVencimento);

        if (request.AgendamentoId is not null && request.PacienteId is not null)
        {
            lancamento.VincularAgendamento(request.AgendamentoId.Value, request.PacienteId.Value);
        }
        else if (request.PacienteId is not null)
        {
            lancamento.VincularPaciente(request.PacienteId.Value);
        }

        context.Lancamentos.Add(lancamento);
        await context.SaveChangesAsync(cancellationToken);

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