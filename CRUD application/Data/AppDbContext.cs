using CRUD_application.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_application.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("Customers");
                e.Property(c => c.FullName).IsRequired().HasMaxLength(200);
                e.Property(c => c.Email).IsRequired().HasMaxLength(200);
                e.Property(c => c.CreatedAt).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                e.Property(o => o.Status).IsRequired().HasMaxLength(50);
                e.Property(o => o.OrderDate).HasDefaultValueSql("NOW()");
                e.HasOne(o => o.Customer)
                 .WithMany(c => c.Orders)
                 .HasForeignKey(o => o.CustomerId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(e =>
            {
                e.ToTable("OrderItems");
                e.Property(oi => oi.ProductName).IsRequired().HasMaxLength(300);
                e.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
                e.HasOne(oi => oi.Order)
                 .WithMany(o => o.OrderItems)
                 .HasForeignKey(oi => oi.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
