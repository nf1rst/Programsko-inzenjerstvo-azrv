using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AzrvContext context;
        public IUserRepo Users { get; }
        public ISkillRepo Skills { get; }
        public IUserSkillRepo UserSkills { get; }
        public IUserUserRepo UserUser { get; }
        public IAdvertisementRepo Advertisements { get ; }
        public ISkillCategoryRepo SkillCategories { get; }

        public ILocationRepo Locations { get; }

        public UnitOfWork(
            AzrvContext context,
            IUserRepo users,
            ISkillRepo skills,
            IUserSkillRepo userSkills,
            IUserUserRepo userUser,
            IAdvertisementRepo advertisements,
            ISkillCategoryRepo skillCategories,
            ILocationRepo locations
            )
        {
            this.context = context;
            this.Users = users;
            this.Skills = skills;
            this.UserSkills = userSkills;
            this.UserUser = userUser;
            this.Advertisements = advertisements;
            this.SkillCategories= skillCategories;
            this.Locations = locations;
        }
        public void Dispose()
        {
            context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
