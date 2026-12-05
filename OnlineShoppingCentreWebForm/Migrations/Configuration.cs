namespace OnlineShoppingCentreWebForm.Migrations
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using OnlineShoppingCentreWebForm.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using OnlineShoppingCentreWebForm.Data;

    internal sealed class Configuration : DbMigrationsConfiguration<OnlineShoppingCentreWebForm.Data.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            AutomaticMigrationDataLossAllowed = false;
        }

        protected override void Seed(ApplicationDbContext context)
        {
            base.Seed(context);

            // Create RoleManager.
            var roleManager = new RoleManager<IdentityRole>(
                new RoleStore<IdentityRole>(context)
            );

            // Create UserManager.
            var userManager = new UserManager<ApplicationUser>(
                new UserStore<ApplicationUser>(context)
            );

            // Create Admin role if it does not exist.
            if (!roleManager.RoleExists("Admin"))
            {
                var result = roleManager.Create(new IdentityRole("Admin"));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create Admin role: " +
                        string.Join(", ", result.Errors)
                    );
                }
            }

            // Create User role if it does not exist.
            if (!roleManager.RoleExists("User"))
            {
                var result = roleManager.Create(new IdentityRole("User"));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create User role: " +
                        string.Join(", ", result.Errors)
                    );
                }
            }

            // Default administrator account.
            string adminEmail = "appadmin@shoppingcentre.com";
            string adminPassword = "Password@123";
            string firstName = "App";
            string lastName = "Admin";

            // Check whether the administrator already exists.
            var adminUser = userManager.FindByEmail(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = firstName,
                    LastName = lastName,
                };

                var result = userManager.Create(adminUser, adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create administrator: " +
                        string.Join(", ", result.Errors)
                    );
                }
            }

            // Ensure the administrator belongs to the Admin role.
            if (!userManager.IsInRole(adminUser.Id, "Admin"))
            {
                var result = userManager.AddToRole(adminUser.Id, "Admin");

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to assign Admin role: " +
                        string.Join(", ", result.Errors)
                    );
                }
            }
        }
    }
}
