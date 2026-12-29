using FlorivaDataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaDataAccess.Data
{
    public class FlorivaDbContext : DbContext
    {
        public FlorivaDbContext(DbContextOptions<FlorivaDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Nursery> Nurseries { get; set; }
        public DbSet<GardeningService> GardeningServices { get; set; }
        public DbSet<ServiceBooking> ServiceBookings { get; set; }


        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<Review> Reviews { get; set; }


        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Notification> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var cascadeRelationships = new HashSet<(string, string)>
            {
                // User-related
                ("User", "UserRole"),
                ("Role", "UserRole"),
                ("User", "Cart"),
                ("User", "Notification"),
                ("User", "Review"),

                // Cart-related
                ("Cart", "CartItem"),
                ("Product", "CartItem"),

                // Order-related
                ("Order", "OrderItem"),

                // Product-related
                ("Product", "ProductImage"),
                ("Product", "Inventory"),
                ("Product", "Review"),

                // Gardening service-related
                ("GardeningService", "Review")
            };

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var relationship in entityType.GetForeignKeys())
                {
                    string principalEntity =
                        relationship.PrincipalEntityType.ClrType.Name;

                    string dependentEntity =
                        entityType.ClrType.Name;

                    if (cascadeRelationships.Contains(
                        (principalEntity, dependentEntity)))
                    {
                        relationship.DeleteBehavior = DeleteBehavior.Cascade;
                    }
                    else
                    {
                        relationship.DeleteBehavior = DeleteBehavior.NoAction;
                    }
                }
            }
        }
    }
}
