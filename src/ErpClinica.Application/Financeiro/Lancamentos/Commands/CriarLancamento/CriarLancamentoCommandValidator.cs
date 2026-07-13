using ErpClinica.Domain.Enums;
using FluentValidation;

namespace ErpClinica.Application.Financeiro.Lancamentos.Commands.CriarLancamento;

public class CriarLancamentoCommandValidator : AbstractValidator<CriarLancamentoCommand>
{
    public CriarLancamentoCommandValidator()
    {
        RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("Descrição é obrigatória.")
            .MaximumLength(200);

        RuleFor(x => x.Valor)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero.");

        RuleFor(x => x.Tipo)
            .NotEmpty()
            .Must(tipo => Enum.TryParse<TipoLancamento>(tipo, ignoreCase: true, out _))
            .WithMessage("Tipo deve ser 'Receita' ou 'Despesa'.");

        RuleFor(x => x.DataVencimento)
            .NotEmpty();
    }
}