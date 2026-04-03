using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StorageIS.Domain.Entities;
using StorageIS.Infrastructure.Identity;

namespace StorageIS.Infrastructure.Persistence;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<Item> Items => Set<Item>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Warehouse>(b =>
        {
            b.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<Item>(b =>
        {
            b.HasIndex(x => x.Name);
            b.HasIndex(x => x.Sku);
        });

        builder.Entity<StockMovement>(b =>
        {
            b.Property(x => x.Quantity).HasPrecision(18, 4);

            b.HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.WarehouseId, x.ItemId, x.OccurredAt });
        });
    }
}
