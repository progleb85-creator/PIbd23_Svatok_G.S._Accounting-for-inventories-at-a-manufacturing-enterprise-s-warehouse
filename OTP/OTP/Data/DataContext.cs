using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace OTP.Data;

public sealed class DataContext : DbContext
{
    private readonly ILoggerFactory? _loggerFactory;

    public DataContext()
    {
    }

    public DataContext(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory;
    }

    public DbSet<Material> Materials => Set<Material>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<ProductMaterial> ProductMaterials => Set<ProductMaterial>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<MovementItem> MovementItems => Set<MovementItem>();

    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(AppConfiguration.Load().GetConnectionString("Default"));

        if (_loggerFactory is not null)
        {
            optionsBuilder.UseLoggerFactory(_loggerFactory);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Navigation(product => product.Norms)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<StockMovement>()
            .Navigation(movement => movement.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<ProductMaterial>(entity =>
        {
            entity.HasKey(link => new { link.ProductId, link.MaterialId });

            entity.HasOne<Product>()
                .WithMany(product => product.Norms)
                .HasForeignKey(link => link.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(link => link.Material)
                .WithMany()
                .HasForeignKey(link => link.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovementItem>(entity =>
        {
            entity.HasKey(item => new { item.StockMovementId, item.MaterialId });

            entity.HasOne(item => item.Movement)
                .WithMany(movement => movement.Items)
                .HasForeignKey(item => item.StockMovementId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Material)
                .WithMany()
                .HasForeignKey(item => item.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockMovement>()
            .HasOne(movement => movement.Warehouse)
            .WithMany()
            .HasForeignKey(movement => movement.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseRequest>()
            .HasOne(request => request.Material)
            .WithMany()
            .HasForeignKey(request => request.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
