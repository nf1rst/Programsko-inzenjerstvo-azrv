using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Implementations.Services.Factory;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Factory;
using prog_ing_azrv.Server.Interfaces.Services.Observers;
using prog_ing_azrv.Server.Interfaces.Services.Rules;
using prog_ing_azrv.Server.Mapper;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Integration
{
    public abstract class IntegrationTestBase : IDisposable
    {
        private readonly SqliteConnection connection = new("DataSource=:memory:");
        private readonly ServiceProvider provider;

        protected readonly IMeetingResponseObserver observer = Substitute.For<IMeetingResponseObserver>();
        protected readonly IAdPublishingRule rule = Substitute.For<IAdPublishingRule>();

        protected IntegrationTestBase()
        {
            connection.Open();

            var services = new ServiceCollection();
            services.AddDbContext<AzrvContext>(c => c.UseSqlite(connection));

            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<ISkillRepo, SkillRepo>();
            services.AddScoped<IUserSkillRepo, UserSkillRepo>();
            services.AddScoped<IUserUserRepo, UserUserRepo>();
            services.AddScoped<IAdvertisementRepo, AdvertisementRepo>();
            services.AddScoped<ISkillCategoryRepo, SkillCategoryRepo>();
            services.AddScoped<ILocationRepo, LocationRepo>();
            services.AddScoped<IMeetingRepo, MeetingRepo>();
            services.AddScoped<IMeetingRequestRepo, MeetingRequestRepo>();
            services.AddScoped<IMeetingReviewRepo, MeetingReviewRepo>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
            services.AddSingleton<IMeetingFactory, MeetingFactory>();
            services.AddSingleton<ILoggerFactory, LoggerFactory>();

            services.AddSingleton(observer);
            services.AddSingleton(rule);

            services.AddScoped<IAdvertisementService, AdvertisementService>();
            services.AddScoped<IMeetingService, MeetingService>();
            services.AddScoped<IMeetingReviewService, MeetingReviewService>();
            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<ISkillCategoryService, SkillCategoryService>();

            provider = services.BuildServiceProvider();

            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<AzrvContext>().Database.EnsureCreated();
        }
        protected IServiceScope NewRequest() => provider.CreateScope();

        protected async Task<T> RunAsync<T>(Func<IServiceProvider, Task<T>> action)
        {
            using var scope = NewRequest();
            return await action(scope.ServiceProvider);
        }
        protected async Task SeedAsync(Action<AzrvContext> seed)
        {
            using var scope = NewRequest();
            var ctx = scope.ServiceProvider.GetRequiredService<AzrvContext>();
            seed(ctx);
            await ctx.SaveChangesAsync();
        }
        protected async Task<TResult> QueryAsync<TResult>(Func<AzrvContext, Task<TResult>> query)
        {
            using var scope = NewRequest();
            return await query(scope.ServiceProvider.GetRequiredService<AzrvContext>());
        }
        protected async Task<(int skillId, int locationId)> SeedWorldAsync()
        {
            var category = new SkillCategory { Name = "Music" };
            var skill = new Skill { Name = "guitar", SkillCategory = category };
            var location = new Location { Address = "Ilica 1", Description = "cafe" };
            await SeedAsync(ctx =>
            {
                ctx.Users.AddRange(
                    new User { Id = "owner", UserName = "owner" },
                    new User { Id = "requester", UserName = "requester" },
                    new User { Id = "stranger", UserName = "stranger" });
                ctx.Skills.Add(skill);
                ctx.Location.Add(location);
            });
            await SeedAsync(ctx => ctx.UserSkills.Add(new UserSkill
            {
                UserID = "owner",
                SkillID = skill.Id,
                WantedStatusId = 2,
                SkillLevelID = 1
            }));
            return (skill.Id, location.Id);
        }
        public void Dispose()
        {
            provider.Dispose();
            connection.Dispose();
        }
    }
}
