using ErpClinica.Domain.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ErpClinica.Infrastructure.Persistence.Configurations;

public class LancamentoConfiguration : IEntityTypeConfiguration<Lancamento>
{
    public void Configure(EntityTypeBuilder<Lancamento> builder)
    {
        builder.ToTable("lancamentos");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Descricao)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(l => l.Valor)
            .HasColumnType("numeric(12,2)")
            .IsRequired();

        builder.Property(l => l.Tipo)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(l => l.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(l => l.DataVencimento)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(l => l.DataPagamento)
            .HasColumnType("date");

        builder.HasIndex(l => l.Status);
        builder.HasIndex(l => l.DataVencimento);
        builder.HasIndex(l => l.PacienteId);
    }
}