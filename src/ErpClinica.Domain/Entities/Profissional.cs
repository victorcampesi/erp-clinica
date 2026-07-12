namespace ErpClinica.Domain.Entities;

public class Profissional
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string RegistroConselho { get; private set; } = string.Empty;
    public bool Ativo { get; private set; }

    private readonly List<ProfissionalEspecialidade> _especialidades = new();
    public IReadOnlyCollection<ProfissionalEspecialidade> Especialidades => _especialidades.AsReadOnly();

    private Profissional() {}

    public Profissional(string nome, string registroConselho)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome do profissional é obrigatório.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(registroConselho))
        {
            throw new ArgumentException("Registro no conselho é obrigatório.", nameof(registroConselho));
        }

        Id = Guid.NewGuid();
        Nome = nome;
        RegistroConselho = registroConselho;
        Ativo = true;
    }

    public void AtribuirEspecialidades(Guid especialidadeId, DateOnly atuaDesde, bool comoPrincipal = false)
    {
        if (_especialidades.Any(e => e.EspecialidadeId == especialidadeId))
        {
            throw new InvalidOperationException("Profissional já possui essa especialidade atribuída.");
        }

        if (comoPrincipal)
        {
            foreach (var especialidade in _especialidades)
            {
                especialidade.RemoverComoPrincipal();
            }
        }

        _especialidades.Add(new ProfissionalEspecialidade(Id, especialidadeId, atuaDesde, comoPrincipal));
    }

    public void Inativar() => Ativo = false;
}