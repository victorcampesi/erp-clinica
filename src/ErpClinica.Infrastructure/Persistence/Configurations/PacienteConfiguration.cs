using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
   public void Configure(EntityTypeBuilder<Paciente> builder)
    {
    builder.ToTable("Pacientes");

    builder.HasKey(p => p.Id);

    builder.Property(p => p.NomeCompleto)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(p => p.DataNascimento)
        .IsRequired();

    builder.HasMany(p => p.Identificadores)
        .WithOne()
        .HasForeignKey(i => i.PacienteId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.Metadata.FindNavigation(nameof(Paciente.Identificadores))!
        .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}