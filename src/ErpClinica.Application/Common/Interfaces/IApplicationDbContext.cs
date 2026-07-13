using ErpClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Paciente> Pacientes { get; }
    DbSet<Lancamento> Lancamentos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}