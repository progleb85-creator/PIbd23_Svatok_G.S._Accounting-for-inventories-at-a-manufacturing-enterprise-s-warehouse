using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Entities;

namespace OTP.Data;

public class DataContext : DbContext
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=warehouse_accounting;Username=postgres;Password=Marzipan05";

    private readonly ILoggerFactory? _loggerFactory;

    public DbSet<Material> Materials { get; set; } = null!;

    public DbSet<Product> Products { get; set; } = null!;

    public DbSet<Warehouse> Warehouses { get; set; } = null!;

    public DbSet<ProductionIssue> ProductionIssues { get; set; } = null!;

    public DbSet<MaterialProductionIssue> MaterialProductionIssues { get; set; } = null!;

    public DbSet<DefectReturn> DefectReturns { get; set; } = null!;

    public DbSet<PurchaseRequest> PurchaseRequests { get; set; } = null!;

    public DataContext()
    {
    }

    public DataContext(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(ConnectionString);
        if (_loggerFactory != null)
        {
            optionsBuilder.UseLoggerFactory(_loggerFactory);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductionIssue>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductionIssue>()
            .HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductionIssue>()
            .HasMany(x => x.Materials)
            .WithOne()
            .HasForeignKey(x => x.ProductionIssueId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MaterialProductionIssue>()
            .HasOne(x => x.Material)
            .WithMany()
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DefectReturn>()
            .HasOne(x => x.Material)
            .WithMany()
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DefectReturn>()
            .HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseRequest>()
            .HasOne(x => x.Material)
            .WithMany()
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
