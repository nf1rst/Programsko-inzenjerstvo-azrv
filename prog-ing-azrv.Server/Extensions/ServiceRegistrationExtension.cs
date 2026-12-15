using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Implementations.Services.Facade;
using prog_ing_azrv.Server.Implementations.Services.Factory;
using prog_ing_azrv.Server.Implementations.Services.Observer;
using prog_ing_azrv.Server.Implementations.Services.Rules;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Facade;
using prog_ing_azrv.Server.Interfaces.Services.Factory;
using prog_ing_azrv.Server.Interfaces.Services.Observers;
using prog_ing_azrv.Server.Interfaces.Services.Rules;

namespace prog_ing_azrv.Server.Extensions
{
    public static class ServiceRegistrationExtension
    {
        public static IServiceCollection RegisterServiceAbstractions(this IServiceCollection services)
        {
            services.AddScoped<IUserSErvice, UserService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IAdvertisementService, AdvertisementService>();
            services.AddScoped<ISkillCategoryService, SkillCategoryService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IMeetingService, MeetingService>();
            services.AddScoped<IMeetingReviewService, MeetingReviewService>();

            services.AddScoped<IUserSkillService, UserSkillService>();
            services.AddScoped<IUserUserService, UserUserService>();

            services.AddScoped<IMeetingFactory, MeetingFactory>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IMeetingResponseObserver, CloseAdOnAcceptObserver>();

            services.AddScoped<IAdPublishingFacade, AdPublishingFacade>();

            // Redoslijed registracije = redoslijed lanca pravila objave oglasa
            services.AddScoped<IAdPublishingRule, SkillIsOfferedRule>();
            services.AddScoped<IAdPublishingRule, LocationExistsRule>();

            services.AddScoped<IProfileService, ProfileService>();
            return services;
        }
            
    }
}
