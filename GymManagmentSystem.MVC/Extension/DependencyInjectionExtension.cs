using GymManagmentSystem.DAL.Repository.Classes;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PLL.Repository.Classes;
using GymManagmentSystem.PLL.Repository.Interface;
using GymManagmentSystem.PLL.Services.Analytics.Interface;
using GymManagmentSystem.PLL.Services.Analytics.Interface.Classes;
using GymManagmentSystem.PLL.Services.Attachment.Classes;
using GymManagmentSystem.PLL.Services.Attachment.Interface;
using GymManagmentSystem.PLL.Services.Booking.BookingClasses;
using GymManagmentSystem.PLL.Services.Booking.Interface;
using GymManagmentSystem.PLL.Services.Members.Classes;
using GymManagmentSystem.PLL.Services.Members.Interfaces;
using GymManagmentSystem.PLL.Services.MemberShip.Classes;
using GymManagmentSystem.PLL.Services.MemberShip.Interface;
using GymManagmentSystem.PLL.Services.Sessions.Interface;
using GymManagmentSystem.PLL.Services.Sessions.SessionsClasses;
using GymManagmentSystem.PLL.Services.Trainers.Class;
using GymManagmentSystem.PLL.Services.Trainers.Interface;

namespace GymManagmentSystem.PL.Extension;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IMemberServices, MemberServices>();
        services.AddScoped<IplanRepository, PlanRepository>();
        services.AddScoped<ItrainerServices, TrainerServices>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ImemberRepository, MemberRepository>();
        services.AddScoped<ISessionsRepository, SessionsRepository>();
        services.AddScoped<ISessionsServices, SessionServices>();
        services.AddScoped<IAnalyticsServices, AnalyticsServices>();
        services.AddScoped<IAttachmentService, AttachmentService>();
        services.AddScoped<IMemberShipRepository, MemberShipRepository>();
        services.AddScoped<IMembershipServices, MembershipServices>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingServices, BookingServices>();
        services.AddScoped<DashboardHub>();
        return services;
    }
}
