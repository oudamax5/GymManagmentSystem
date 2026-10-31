
using GymManagmentSystem.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagmentSystem.DAL.Date.DataSeed;

public static class IdentityDataSeeding
{
    public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager,ILogger logger)
    {
        var hasUser = await userManager.Users.AnyAsync();
        var hasRole = await roleManager.Roles.AnyAsync();
        if (hasRole && hasUser) return;
        if (!hasRole)
        {
            var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin"),
            };
            foreach (var role in roles)
            {
                if(! await roleManager.RoleExistsAsync(role.Name!))
                {
                    var RoleResult = await roleManager.CreateAsync(role);
                    if (!RoleResult.Succeeded)
                    {
                        logger.LogError("Failed To Create Role");
                    }
                }
            }
        }
        if (!hasUser)
        {
            var MainUser = new ApplicationUser()
            {
                FirstName = "Mahmoud ",
                LastName = "Mohamed",
                Email = "MahmoudMohamed@gmail.com",
                UserName = "MahmoudMohamed",
                PhoneNumber = "1234567890",
            };
            await userManager.CreateAsync(MainUser,"P@ssw0rd");
            await userManager.AddToRoleAsync(MainUser, "SuperAdmin");
            var User = new ApplicationUser()
            {
                FirstName = "Mohamed ",
                LastName = "Shabban",
                Email = "MohamedShabban@gmail.com",
                UserName = "MohamedShabban",
                PhoneNumber = "1234567880",

            };
            await userManager.CreateAsync(User, "P@ssw0rd123");
            await userManager.AddToRoleAsync(User, "Admin");
        }
    }
}
