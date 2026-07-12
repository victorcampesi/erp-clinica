namespace ErpClinica.Domain.Entities;

public class Especialidade
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }

    private Especialidade() {}

    public Especialidade(string nome, string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome da especialidade é obrigatório.", nameof(nome));
        }

        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
    }
}