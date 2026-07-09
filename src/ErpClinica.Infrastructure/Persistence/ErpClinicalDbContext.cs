using Microsoft.EntityFrameworkCore;

namespace ErpClinica.Infrastructure.Persistence;

public class ErpClinicalDbContext : DbContext
{
    public ErpClinicalDbContext(DbContextOptions<ErpClinicalDbContext> options) : base(options)
    {
        
    }
}