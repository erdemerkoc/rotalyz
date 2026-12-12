using Microsoft.EntityFrameworkCore;
using rotalyz.Model.Entity;
using Rotalyz.Entities;

namespace Rotalyz.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Shop> Shops => Set<Shop>();

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<Product> Products => Set<Product>();
        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset UpdatedDate { get; set; }

       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Order: Müşteri ilişkisi
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(u => u.CustomerOrders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Order: Kurye ilişkisi
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Courier)
                .WithMany(u => u.CourierOrders)
                .HasForeignKey(o => o.CourierId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Shop: Dükkan sahibi ilişkisi
            modelBuilder.Entity<Shop>()
                .HasOne(s => s.Owner)
                .WithMany()
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Shop - Order: Dükkanın siparişleri
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Shop)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            // E-posta benzersiz olmalı
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Shop)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
            //OrderItem tablosunun hem Order hem de Product tablolarıyla olan ilişkilerini tanımlar.
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // MySQL bağlantısında indeks ve ondalık hassasiyet uyumluluğu
            // (Yerel SQL Server model snapshot'ını bozmamak için yalnızca SQL Server dışı sağlayıcılarda uygulanır)
            if (!Database.IsSqlServer())
            {
                modelBuilder.Entity<User>()
                    .Property(u => u.Email)
                    .HasMaxLength(255);

                modelBuilder.Entity<Order>()
                    .Property(o => o.TotalPrice)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<OrderItem>()
                    .Property(oi => oi.UnitPrice)
                    .HasPrecision(18, 2);
            }
        }

        public override int SaveChanges()
        {
            SetDates();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetDates();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetDates()
        {
            var entries = ChangeTracker.Entries();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedDate").CurrentValue =
                        DateTimeOffset.UtcNow;

                    entry.Property("UpdatedDate").CurrentValue =
                        DateTimeOffset.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property("UpdatedDate").CurrentValue =
                        DateTimeOffset.UtcNow;
                }
            }
        }

        
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();


    }
}