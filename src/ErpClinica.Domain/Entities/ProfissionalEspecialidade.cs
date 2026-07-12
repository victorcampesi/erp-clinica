namespace ErpClinica.Domain.Entities;

public class ProfissionalEspecialidade
{
    public Guid Id { get; private set; }
    public Guid ProfissionalId { get; private set; }
    public Guid EspecialidadeId { get; private set; }
    public DateOnly AtuaDesde { get; private set; }
    public bool Principal { get; private set; }

    public Profissional Profissional { get; private set; } = null!;
    public Especialidade Especialidade { get; private set; } = null!;

    private ProfissionalEspecialidade() {}

    public ProfissionalEspecialidade(Guid profissionalId, Guid especialidadeId, DateOnly atuaDesde, bool principal = false)
    {
        Id = Guid.NewGuid();
        ProfissionalId = profissionalId;
        EspecialidadeId = especialidadeId;
        AtuaDesde = atuaDesde;
        Principal = principal;
    }

    public void DefinirComoPrincipal() => Principal = true;
    public void RemoverComoPrincipal() => Principal = false;
}