using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class SkillCategoryRepo : ISkillCategoryRepo
    {
        private readonly AzrvContext context;
        public SkillCategoryRepo(AzrvContext context)
        {
            this.context = context;
        }
        public Task DeleteAsync(SkillCategory category)
        {
            context.SkillCategory.Remove(category);
            return Task.CompletedTask;
        }

        public async Task<ICollection<SkillCategory>> GetAllAsync()
        {
            return await context.SkillCategory.ToListAsync();
        }

        public async Task<SkillCategory?> GetByIdAsync(int id)
        {
            return await context.SkillCategory.FirstOrDefaultAsync(sc => sc.Id == id);
        }

        public Task<bool> HasSkillsAsync(int id)
        {
            return context.Skills.AnyAsync(s => s.SkillCategoryID == id);
        }

        public async Task InsertAsync(SkillCategory category)
        {
            await context.SkillCategory.AddAsync(category);
        }

        public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return context.SkillCategory.AnyAsync(sc => sc.Name == name);
        }
    }
}
