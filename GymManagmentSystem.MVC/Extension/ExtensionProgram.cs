using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Date.DataSeed;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.MVC;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.PL.Extension;

public static class ExtensionProgram
{
    public static async Task SeedDataAndApplyPendingMigration(this WebApplication app)
    {

        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        var Logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        var UserManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var RoleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var PendingMigration = await dbContext.Database.GetPendingMigrationsAsync();
        if (PendingMigration.Any())
            await dbContext.Database.MigrateAsync();
        var SeedFolerPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "SeedData", "PlanModel");
        await PlanDataSeeding.SeedAsync(dbContext, SeedFolerPath, Logger);
        await IdentityDataSeeding.SeedIdentityDataAsync(RoleManger, UserManger, Logger);
    }
}
