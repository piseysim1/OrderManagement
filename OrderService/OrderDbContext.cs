
using Microsoft.EntityFrameworkCore;
using OrderService.Models;
using static OrderService.Config.ConfigKeys;

namespace OrderService;

public class OrderDbContext(IConfiguration configuration): DbContext
{
    private readonly IConfiguration _configuration = configuration;
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql(_configuration.GetConnectionString(DatabaseConfigKeys.ConnectionString),
            x => x.MigrationsHistoryTable(DatabaseConfigKeys.SampleVersion));
        base.OnConfiguring(options);

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.CustomerName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.Property(o => o.Status)
                .HasMaxLength(50);

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);
        });

        // Add order_ prefix to table names
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();

            if (tableName != null)
            {
                entityType.SetTableName($"order_{tableName}");
            }
        }
    }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }
}
