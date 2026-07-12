using ErpClinica.Domain.Enums;

namespace ErpClinica.Domain.Entities;

public class Paciente
{
    public Guid Id { get; private set; }
    public string NomeCompleto { get; private set; } = string.Empty;
    public DateOnly DataNascimento { get; private set; } 
    public bool Ativo { get; private set; }

    private readonly List<IdentificadorPaciente> _identificadores = new();
    public IReadOnlyCollection<IdentificadorPaciente> Identificadores => _identificadores.AsReadOnly();

    private Paciente() {}

    public Paciente(string nomeCompleto, DateOnly dataNascimento)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto))
        {
            throw new ArgumentException("Nome do paciente é obrigatório.", nameof(nomeCompleto));
        }

        Id = Guid.NewGuid();
        NomeCompleto = nomeCompleto;
        DataNascimento = dataNascimento;
        Ativo = true;
    }

    public void AdicionarIdentificador(TipoIdentificador tipo, string valor)
    {
        if (_identificadores.Any(i => i.Tipo == tipo))
        {
            throw new InvalidOperationException($"Paciente já possui um identificador do tipo {tipo}.");
        }

        _identificadores.Add(new IdentificadorPaciente(tipo, valor));
    }

    public void Inativar() => Ativo = false;
}