using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Fisioterapia.Infrastructure.Context;

// Lo usan los comandos de migraciones (Add-Migration, Update-Database)
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<FisioterapiaDbContext>
{
    public FisioterapiaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FisioterapiaDbContext>();
        optionsBuilder.UseSqlServer("Data Source=MSI\\SQLEXPRESS;Initial Catalog=FisioterapiaDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=30");

        return new FisioterapiaDbContext(optionsBuilder.Options);
    }
}
