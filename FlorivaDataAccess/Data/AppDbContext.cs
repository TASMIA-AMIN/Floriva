using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Nursery> Nurseries { get; set; }
        public DbSet<GardeningService> GardeningServices { get; set; }
        public DbSet<ServiceBooking> ServiceBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // UNIQUE constraint
            modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Role>().HasIndex(x => x.RoleName).IsUnique();
            modelBuilder.Entity<UserRole>().HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
            modelBuilder.Entity<Nursery>().HasIndex(x => x.UserId).IsUnique();

            // Default value
            modelBuilder.Entity<User>().Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<User>().Property(x => x.IsActive).HasDefaultValue(true);
            modelBuilder.Entity<Nursery>().Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Nursery>().Property(x => x.VerificationStatus).HasDefaultValue("Pending");
            modelBuilder.Entity<GardeningService>().Property(x => x.ApprovalStatus).HasDefaultValue("Pending");
            modelBuilder.Entity<GardeningService>().Property(x => x.IsActive).HasDefaultValue(true);
            modelBuilder.Entity<ServiceBooking>().Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<ServiceBooking>().Property(x => x.BookingStatus).HasDefaultValue("Pending");

            // Data seeding
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Seller" },
                new Role { RoleId = 3, RoleName = "Customer" }
            );

            // Password: admin, seller, customer 
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FullName = "Test Admin", Email = "admin@test.com", PhoneNumber = "01700000001", Address = "Dhaka", CreatedAt = new DateTime(2026, 12, 28), PasswordHash = "AQAAAAIAAYagAAAAEBEhVhOQzEkz5V6DMCTs3eAbnfoU5J/bmdUq88g6Pi71uBui7AugpPfoOwEmT1TJtQ==" },
                new User { UserId = 2, FullName = "Test Seller", Email = "seller@test.com", PhoneNumber = "01700000002", Address = "Mirpur, Dhaka", CreatedAt = new DateTime(2026, 12, 28), PasswordHash = "AQAAAAIAAYagAAAAEFuigVgBrO1HXKY0GLNO1nnpC2Z6Zo6Q0UKzoCJV02EZ3rTc6MJ+atrK+dvrJFnEoA==" },
                new User { UserId = 3, FullName = "Test Customer", Email = "customer@test.com", PhoneNumber = "01700000003", Address = "Uttara, Dhaka", CreatedAt = new DateTime(2026, 12, 28), PasswordHash = "AQAAAAIAAYagAAAAEAbf69Nl7U7jh0ClcW+b+HPoFLwdvthYX3SWC4hh1whaB1QuSP+9iozGT974sqQB8A==" }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserRoleId = 1, UserId = 1, RoleId = 1 },
                new UserRole { UserRoleId = 2, UserId = 2, RoleId = 2 },
                new UserRole { UserRoleId = 3, UserId = 3, RoleId = 3 }
            );

            modelBuilder.Entity<Nursery>().HasData(
                new Nursery { NurseryId = 1, UserId = 2, NurseryName = "Green Leaf Nursery", Description = "Plants, pots and garden care", Address = "Mirpur, Dhaka", ContactNumber = "01700000002", VerificationStatus = "Approved", CreatedAt = new DateTime(2026, 12, 28) }
            );

            modelBuilder.Entity<GardeningService>().HasData(
                new GardeningService { GardeningServiceId = 1, NurseryId = 1, ServiceName = "Garden Cleaning", Description = "Weeding, trimming and waste removal", Price = 1500, ApprovalStatus = "Approved" },
                new GardeningService { GardeningServiceId = 2, NurseryId = 1, ServiceName = "Rooftop Garden Setup", Description = "Planning, pots, soil and planting", Price = 8000, ApprovalStatus = "Pending" }
            );

            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes()
                .Where(x => x.ClrType != typeof(UserRole))
                .SelectMany(x => x.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}