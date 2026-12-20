using CivicFix.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CivicFix.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "Admin", "Officer", "Citizen" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@civicfix.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
        
        var officerEmail = "officer@civicfix.com";
        if (await userManager.FindByEmailAsync(officerEmail) == null)
        {
            var officer = new IdentityUser
            {
                UserName = officerEmail,
                Email = officerEmail,
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(officer, "Officer@123");
            if (res.Succeeded)
                await userManager.AddToRoleAsync(officer, "Officer");
        }

        foreach (var u in userManager.Users.ToList())
        {
            var roles = await userManager.GetRolesAsync(u);
            if (roles.Count == 0)
                await userManager.AddToRoleAsync(u, "Citizen");
        }

        if (!await db.Departments.AnyAsync())
        {
            var roads = new Department { Name = "Roads" };
            var sanitation = new Department { Name = "Sanitation" };
            var electricity = new Department { Name = "Electricity" };
            var water = new Department { Name = "Water Supply" };
            db.Departments.AddRange(roads, sanitation, electricity, water);
            await db.SaveChangesAsync();

            db.Categories.AddRange(
                new Category { Name = "Pothole / Road Damage", DepartmentId = roads.Id },
                new Category { Name = "Garbage", DepartmentId = sanitation.Id },
                new Category { Name = "Streetlight", DepartmentId = electricity.Id },
                new Category { Name = "Water Leakage", DepartmentId = water.Id }
            );
            await db.SaveChangesAsync();
        }
    }
}