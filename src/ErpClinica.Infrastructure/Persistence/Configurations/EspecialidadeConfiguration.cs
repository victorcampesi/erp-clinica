using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class EspecialidadeConfiguration : IEntityTypeConfiguration<Especialidade>
{
    public void Configure(EntityTypeBuilder<Especialidade> builder)
    {
    builder.ToTable("Especialidades");

    builder.HasKey(e => e.Id);

    builder.Property(e => e.Nome)
        .IsRequired()
        .HasMaxLength(150);

    builder.Property(e => e.Descricao)
        .HasMaxLength(500);
    }
}