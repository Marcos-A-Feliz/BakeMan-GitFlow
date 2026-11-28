using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BakeryControlSystem.Data.DB
{
    public class BakeryDbContextFactory : IDesignTimeDbContextFactory<BakeryDbContext>
    {
        public BakeryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BakeryDbContext>();

            // Cadena de conexión DIRECTA (sin appsettings.json para diseño)
            var connectionString = "Data Source=bakeman.db"; optionsBuilder.UseSqlite(connectionString);
            optionsBuilder.UseSqlite(connectionString);

            return new BakeryDbContext(optionsBuilder.Options);
        }
    }
}