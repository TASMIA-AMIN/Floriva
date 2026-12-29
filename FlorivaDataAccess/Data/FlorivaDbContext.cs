using FlorivaDataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace FlorivaDataAccess.Data;

public class FlorivaDbContext : DbContext
{
    public FlorivaDbContext(DbContextOptions<FlorivaDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Nursery> Nurseries => Set<Nursery>();
    public DbSet<GardeningService> GardeningServices => Set<GardeningService>();
    public DbSet<ServiceBooking> ServiceBookings => Set<ServiceBooking>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Product>().Property(x => x.ApprovalStatus)
            .HasConversion<string>().HasMaxLength(20).HasDefaultValue(FlorivaDataAccess.Enums.ApprovalStatus.Pending);
        modelBuilder.Entity<Product>().Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Product>().Property(x => x.IsActive).HasDefaultValue(true);

        modelBuilder.Entity<ProductImage>().Property(x => x.UploadedAt).HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Inventory>().HasIndex(x => x.ProductId).IsUnique();
        modelBuilder.Entity<Inventory>().Property(x => x.AvailableQuantity).HasDefaultValue(0);
        modelBuilder.Entity<Inventory>().Property(x => x.LowStockThreshold).HasDefaultValue(5);
        modelBuilder.Entity<Inventory>().Property(x => x.LastUpdated).HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<StockTransaction>().Property(x => x.TransactionType)
            .HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<StockTransaction>().Property(x => x.TransactionDate).HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Review>().Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        // Keep the same delete behavior as the shared Floriva database model.
        var cascadeRelationships = new HashSet<(string Principal, string Dependent)>
        {
            ("User", "UserRole"), ("Role", "UserRole"), ("User", "Cart"),
            ("User", "Notification"), ("User", "Review"), ("Cart", "CartItem"),
            ("Product", "CartItem"), ("Order", "OrderItem"), ("Product", "ProductImage"),
            ("Product", "Inventory"), ("Product", "Review"), ("GardeningService", "Review")
        };

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        foreach (var foreignKey in entity.GetForeignKeys())
        {
            var relationship = (foreignKey.PrincipalEntityType.ClrType.Name, entity.ClrType.Name);
            foreignKey.DeleteBehavior = cascadeRelationships.Contains(relationship)
                ? DeleteBehavior.Cascade
                : DeleteBehavior.NoAction;
        }
    }
}
