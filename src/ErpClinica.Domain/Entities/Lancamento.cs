using ErpClinica.Domain.Enums;
using ErpClinica.Domain.Common;

namespace ErpClinica.Domain.Entities;


public class Lancamento : AuditableEntity
{
    public string Descricao { get; private set; } = string.Empty;
    public decimal Valor { get; private set; }
    public TipoLancamento Tipo { get; private set; }
    public StatusLancamento Status { get; private set; }
    public DateOnly DataVencimento { get; private set; }
    public DateOnly? DataPagamento { get; private set; }

    public Guid? PacienteId { get; private set; }
    public Guid? AgendamentoId { get; private set; }

    private Lancamento() { }

    public Lancamento(string descricao, decimal valor, TipoLancamento tipo, DateOnly dataVencimento)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("Descrição do lançamento é obrigatória.", nameof(descricao));
        }

        if (valor <= 0)
        {
            throw new ArgumentException("Valor do lançamento deve ser maior que zero.", nameof(valor));
        }

        Descricao = descricao;
        Valor = valor;
        Tipo = tipo;
        DataVencimento = dataVencimento;
        Status = StatusLancamento.Pendente;
    }

    public void MarcarComoPago(DateOnly dataPagamento)
    {
        if (Status == StatusLancamento.Cancelado)
        {
            throw new InvalidOperationException("Não é possível pagar um lançamento cancelado.");
        }

        Status = StatusLancamento.Pago;
        DataPagamento = dataPagamento;
    }

    public void Cancelar()
    {
        if (Status == StatusLancamento.Pago)
        {
            throw new InvalidOperationException("Não é possível cancelar um lançamento já pago.");
        }

        Status = StatusLancamento.Cancelado;
    }

    public void VincularPaciente(Guid pacienteId)
    {
        if (AgendamentoId is not null)
        {
            throw new InvalidOperationException(
                "Lançamento já vinculado a um agendamento; o paciente é obtido através dele.");
        }

        PacienteId = pacienteId;
    }

    public void VincularAgendamento(Guid agendamentoId, Guid pacienteId)
    {
        AgendamentoId = agendamentoId;
        PacienteId = pacienteId;
    }
}