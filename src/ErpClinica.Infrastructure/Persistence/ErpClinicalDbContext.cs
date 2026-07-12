using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Infrastructure.Persistence;

public class ErpClinicalDbContext : DbContext
{
    public ErpClinicalDbContext(DbContextOptions<ErpClinicalDbContext> options) : base(options)
    {
        
    }

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Especialidade> Especialidades => Set<Especialidade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ErpClinicalDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}