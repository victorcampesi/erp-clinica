using ErpClinica.Domain.Enums;

namespace ErpClinica.Domain.Entities;

public class IdentificadorPaciente
{
    public Guid Id { get; private set; }
    public TipoIdentificador Tipo { get; private set; }
    public string Valor { get; private set; } = string.Empty;
    public Guid PacienteId { get; private set; }

    private IdentificadorPaciente() {}

    public IdentificadorPaciente(TipoIdentificador tipo, string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("Valor de identificador não pode ser vazio.", nameof(valor));
        }

        Id = Guid.NewGuid();
        Tipo = tipo;
        Valor = valor;
    }
}