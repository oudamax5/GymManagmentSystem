using FluentValidation;
using FluentValidation.AspNetCore;
using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.PL.Extension;
using GymManagmentSystem.PLL.Services.Members.FluentValidation;
using GymManagmentSystem.PLL.Services.Members.MemberProfile;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
namespace GymManagmentSystem.MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var Config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            // Serilog Configuration
          
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(Config)
                .CreateLogger();

                builder.Host.UseSerilog();              
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // DbContext
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
           // Application Services(DI Extension)
            builder.Services.AddApplicationServices();
            builder.Services.AddSignalR();
            // AutoMapper & FluentValidation
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<ViewModelValidator>();
            // Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(Config =>
            {
                //Config.Password.RequireLowercase = true;
                //Config.Password.RequireUppercase = true;
                //Config.Password.RequiredLength = 6;

                //Config.User.RequireUniqueEmail = true;
                //Config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                //Config.Lockout.MaxFailedAccessAttempts = 5;
            }) .AddEntityFrameworkStores<GymDbContext>();
        

            var app = builder.Build();
            app.UseSerilogRequestLogging();
            app.MapHub<DashboardHub>("/dashboardhub");
            await app.SeedDataAndApplyPendingMigration();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
