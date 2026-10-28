using Microsoft.EntityFrameworkCore;
using rotalyz.Model.Entity;
using Rotalyz.Entities;

namespace Rotalyz.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Shop> Shops => Set<Shop>();
}
