using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class ProfissionalConfiguration : IEntityTypeConfiguration<Profissional>
{
    public void Configure(EntityTypeBuilder<Profissional> builder)
    {
    builder.ToTable("Profissionais");

    builder.HasKey(p => p.Id);

    builder.Property(p => p.Nome)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(p => p.RegistroConselho)
        .IsRequired()
        .HasMaxLength(50);

    builder.HasMany(p => p.Especialidades)
        .WithOne(pe => pe.Profissional)
        .HasForeignKey(pe => pe.ProfissionalId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.Metadata.FindNavigation(nameof(Profissional.Especialidades))!
        .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}