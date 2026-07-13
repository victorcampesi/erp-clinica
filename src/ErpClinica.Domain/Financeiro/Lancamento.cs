using ErpClinica.Domain.Common;

namespace ErpClinica.Domain.Financeiro;

public enum TipoLancamento
{
    Receita = 1,
    Despesa = 2
}

public enum StatusLancamento
{
    Pendente = 1,
    Pago = 2,
    Vencido = 3,
    Cancelado = 4
}

public class Lancamento : AuditableEntity
{
    public string Descricao { get; private set; } = default!;
    public decimal Valor { get; private set; }
    public TipoLancamento Tipo { get; private set; }
    public StatusLancamento Status { get; private set; }
    public DateOnly DataVencimento { get; private set; }
    public DateOnly? DataPagamento { get; private set; }

    public Guid? PacienteId { get; private set; }
    public Guid? AgendamentoId { get; private set; }

    protected Lancamento() { }

    private Lancamento(
        string descricao,
        decimal valor,
        TipoLancamento tipo,
        DateOnly dataVencimento)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição é obrigatória.", nameof(descricao));

        if (valor <= 0)
            throw new ArgumentException("Valor deve ser maior que zero.", nameof(valor));

        Descricao = descricao;
        Valor = valor;
        Tipo = tipo;
        DataVencimento = dataVencimento;
        Status = StatusLancamento.Pendente;
    }

    public static Lancamento Criar(
        string descricao,
        decimal valor,
        TipoLancamento tipo,
        DateOnly dataVencimento)
    {
        return new Lancamento(descricao, valor, tipo, dataVencimento);
    }

    public void MarcarComoPago(DateOnly dataPagamento)
    {
        if (Status == StatusLancamento.Cancelado)
            throw new InvalidOperationException("Não é possível pagar um lançamento cancelado.");

        Status = StatusLancamento.Pago;
        DataPagamento = dataPagamento;
    }

    public void Cancelar()
    {
        if (Status == StatusLancamento.Pago)
            throw new InvalidOperationException("Não é possível cancelar um lançamento já pago.");

        Status = StatusLancamento.Cancelado;
    }

    public void VincularPaciente(Guid pacienteId) => PacienteId = pacienteId;
    public void VincularAgendamento(Guid agendamentoId) => AgendamentoId = agendamentoId;
}