namespace ErpClinica.Application.Financeiro.Lancamentos.DTOs;

public class LancamentoDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly DataVencimento { get; set; }
    public DateOnly? DataPagamento { get; set; }
    public Guid? PacienteId { get; set; }
    public Guid? AgendamentoId { get; set; }
}