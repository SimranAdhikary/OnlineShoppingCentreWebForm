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

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ASP.NET Identity table names
            modelBuilder.Entity<ApplicationUser>()
                .ToTable("AppUsers");

            modelBuilder.Entity<IdentityRole>()
                .ToTable("AppRoles");

            modelBuilder.Entity<IdentityUserRole>()
                .ToTable("AppUserRoles");

            modelBuilder.Entity<IdentityUserClaim>()
                .ToTable("AppUserClaims");

            modelBuilder.Entity<IdentityUserLogin>()
                .ToTable("AppUserLogins");

            modelBuilder.Entity<Cart>()
                .HasRequired(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);
        }
    }
}