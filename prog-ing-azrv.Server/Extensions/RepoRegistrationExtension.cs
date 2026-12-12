using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Extensions
{
    public static class RepoRegistrationExtension
    {
        public static IServiceCollection RegisterRepositoryInterfaces(this IServiceCollection services) {

            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ISkillRepo, SkillRepo>();
            services.AddScoped<IAdvertisementRepo, AdvertisementRepo>();
            services.AddScoped<ISkillCategoryRepo, SkillCategoryRepo>();
            services.AddScoped<ILocationRepo, LocationRepo>();
            services.AddScoped<IMeetingRepo, MeetingRepo>();
            services.AddScoped<IMeetingRequestRepo, MeetingRequestRepo>();
            services.AddScoped<IMeetingReviewRepo, MeetingReviewRepo>();

            services.AddScoped<IUserSkillRepo, UserSkillRepo>();
            services.AddScoped<IUserUserRepo, UserUserRepo>();

            return services;
        }
    }
}
