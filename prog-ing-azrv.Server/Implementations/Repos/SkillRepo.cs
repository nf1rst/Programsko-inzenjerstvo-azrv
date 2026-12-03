using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class SkillRepo : ISkillRepo
    {
        private readonly AzrvContext context;
        public SkillRepo(AzrvContext context)
        {
            this.context = context;
        }
        public Task DeleteSkillAsync(Skill skill)
        {
            context.Remove(skill);
            return Task.CompletedTask;
        }

        public async Task<ICollection<Skill>> GetAllSkillsWithCategoriesAsync()
        {
            return await context.Skills
                .Include(s => s.SkillCategory)
                .ToListAsync();
        }

        public async Task<Skill> GetSkillWithDetailsByNameAsync(string name)
        {
            return await context.Skills.FirstOrDefaultAsync(s => s.Name == name);
        }

        public async Task InsertSkillAsync(Skill skill)
        {
            await context.Skills.AddAsync(skill);
        }
        public Task<List<Skill>> GetAllAsyncAsync() => context.Skills.AsNoTracking().ToListAsync();

        public Task<bool> ExistsAsync(int id) => context.Skills.AnyAsync(s => s.Id == id);

        public async Task<Skill?> GetByIdAsync(int id)
        {
            return await context.Skills.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> NameExists(string name)
        {
            return await context.Skills.AnyAsync(s => s.Name == name.ToLower());
        }

        public Task<bool> CategoryExistsAsync(int categoryId)
        {
            return context.Set<SkillCategory>().AnyAsync(sc => sc.Id == categoryId);
        }
    }
}
