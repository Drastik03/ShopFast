using Microsoft.AspNetCore.Identity;
using ShopFast.Identity.Models;

namespace ShopFast.Identity.Seed
{
    public static class UserSeed
    {
        public static async Task SeedUsersAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            //// Crear roles si no existen
            //if (!await roleManager.RoleExistsAsync("Admin"))
            //{
            //    await roleManager.CreateAsync(new IdentityRole("Admin"));
            //}

            //if (!await roleManager.RoleExistsAsync("User"))
            //{
            //    await roleManager.CreateAsync(new IdentityRole("User"));
            //}

            //// Crear usuario administrador
            //var adminEmail = "oliverveas34@gmail.com";
            //var adminUser = await userManager.FindByEmailAsync(adminEmail);
            //if (adminUser == null)
            //{
            //    var user = new User
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        FirstName = "System",
            //        LastName = "Admin",
            //        DateOfBirth = new DateTime(1990, 1, 1),
            //        UserName = adminEmail,
            //        Email = adminEmail,
            //        EmailConfirmed = true
            //    };

            //    var result = await userManager.CreateAsync(user, "Admin123!");
            //    if (result.Succeeded)
            //    {
            //        await userManager.AddToRoleAsync(user, "Admin");
            //    }
            //}

            //var commonEmail = "johan.veasnob@outlook.com";
            //var commonUser = await userManager.FindByEmailAsync(commonEmail);
            //if (commonUser == null)
            //{
            //    var user = new User
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        FirstName = "Johan",
            //        LastName = "Veas",
            //        DateOfBirth = new DateTime(1995, 5, 15),
            //        UserName = commonEmail,
            //        Email = commonEmail,
            //        EmailConfirmed = true
            //    };

            //    var result = await userManager.CreateAsync(user, "User123!");
            //    if (result.Succeeded)
            //    {
            //        await userManager.AddToRoleAsync(user, "User");
            //    }
            //}
        }
    }
}