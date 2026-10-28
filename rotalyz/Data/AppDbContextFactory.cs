using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using rotalyz.Data;

namespace Rotalyz.Data;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(DbConnection.connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
