using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .Property(s => s.ShippingCost)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Sales>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Sales)
            .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Sales>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductUniqueId);

            modelBuilder.Entity<Sales>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerUniqueId);

            modelBuilder.Entity<Sales>()
                .HasOne(s => s.PaymentMethod)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.PaymentId);

            modelBuilder.Entity<Sales>()
                .HasOne(s => s.Region)
                .WithMany(r => r.Sales)
                .HasForeignKey(s => s.RegionId);
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sales> Sales { get; set; }





    }
}
