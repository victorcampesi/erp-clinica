using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class ProfissionalEspecialidadeConfiguration : IEntityTypeConfiguration<ProfissionalEspecialidade>
{
    public void Configure(EntityTypeBuilder<ProfissionalEspecialidade> builder)
    {
    builder.ToTable("ProfissionaisEspecialidades");

    builder.HasKey(pe => pe.Id);

    builder.HasIndex(pe => new { pe.ProfissionalId, pe.EspecialidadeId })
        .IsUnique();

    builder.HasOne(pe => pe.Especialidade)
        .WithMany()
        .HasForeignKey(pe => pe.EspecialidadeId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}