using Microsoft.AspNet.Identity.EntityFramework;
using OnlineShoppingCentreWebForm.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace OnlineShoppingCentreWebForm.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        // E-commerce entities
        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Address> Addresses { get; set; }

        public DbSet<FileEntity> Files { get; set; }

        // Product ratings
        public DbSet<ProductRating> ProductRatings { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ASP.NET Identity table names
            modelBuilder.Entity<ApplicationUser>()
                .ToTable("Users");

            modelBuilder.Entity<IdentityRole>()
                .ToTable("Roles");

            modelBuilder.Entity<IdentityUserRole>()
                .ToTable("UserRoles");

            modelBuilder.Entity<IdentityUserClaim>()
                .ToTable("UserClaims");

            modelBuilder.Entity<IdentityUserLogin>()
                .ToTable("UserLogins");

            modelBuilder.Entity<Cart>()
                .HasRequired(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .Ignore(p => p.Files);

            modelBuilder.Entity<Category>()
                .Ignore(c => c.Files);

            // Product - ProductRating relationship
            modelBuilder.Entity<ProductRating>()
                .HasRequired(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId)
                .WillCascadeOnDelete(false);

            // User - ProductRating relationship
            modelBuilder.Entity<ProductRating>()
                .HasRequired(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .WillCascadeOnDelete(false);

            // Prevent duplicate ratings by the same user
            // for the same product.
            modelBuilder.Entity<ProductRating>()
                .HasIndex(r => new { r.ProductId, r.UserId })
                .IsUnique();
        }
    }
}