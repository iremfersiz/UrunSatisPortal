using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrunSatis.API.Models;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        foreach (var role in new[] { AppRoles.Admin, AppRoles.User })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@urunsatis.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Yönetici"
            };
            var create = await userManager.CreateAsync(admin, "Admin123!");
            if (create.Succeeded)
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        }

        if (!await context.Categories.AnyAsync())
        {
            var catElektronik = new Category { Name = "Elektronik", Description = "Telefon, bilgisayar" };
            var catEv = new Category { Name = "Ev & Yaşam", Description = "Mobilya ve dekorasyon" };
            context.Categories.AddRange(catElektronik, catEv);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                new Product
                {
                    Name = "Kablosuz Kulaklık",
                    Description = "Gürültü engelleme",
                    Price = 1299.90m,
                    Stock = 40,
                    IsActive = true,
                    CategoryId = catElektronik.Id
                },
                new Product
                {
                    Name = "Masa Lambası",
                    Description = "LED, dokunmatik",
                    Price = 349m,
                    Stock = 100,
                    IsActive = true,
                    CategoryId = catEv.Id
                });
            await context.SaveChangesAsync();
        }
    }
}
