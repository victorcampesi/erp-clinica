using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class IdentificadorPacienteConfiguration : IEntityTypeConfiguration<IdentificadorPaciente>
{
    public void Configure(EntityTypeBuilder<IdentificadorPaciente> builder)
    {
        builder.ToTable("IdentificadoresPaciente");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Valor)
            .IsRequired()
            .HasMaxLength(50);
    }
}