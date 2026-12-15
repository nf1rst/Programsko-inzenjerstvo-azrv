using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class UserSkillRepo : IUserSkillRepo
    {
        private readonly AzrvContext context;
        public UserSkillRepo(AzrvContext context)
        {
            this.context = context;
        }

        public async Task AddUserSkillAsync(UserSkill userSkill)
        {
             await context.UserSkills.AddAsync(userSkill);
        }

        public async Task<ICollection<UserSkill>> GetUserSkillsByUserIdAsync(string userId)
        {
            return await context.UserSkills
                .Where(us => us.UserID == userId)
                .OrderBy(us=>us.User.UserName)
                .ToListAsync();
        }

        public Task RemoveUserSkillAsync(UserSkill userSkill)
        {
            context.Remove(userSkill);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string userId, int skillId, int status) =>
            context.UserSkills.AnyAsync(s => s.UserID == userId && s.SkillID == skillId && s.WantedStatusId == status);

        public async Task AddAsync(UserSkill userSkill)
        {
            await context.UserSkills.AddAsync(userSkill);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var userSkill = await context.UserSkills.FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);
            if (userSkill is null) return false;
            context.UserSkills.Remove(userSkill);
            await context.SaveChangesAsync();
            return true;
        }

        public Task UpdateUserSkillAsync(UserSkill userSKill)
        {
            context.UserSkills.Update(userSKill);
            return Task.CompletedTask;
        }

        public async Task<ICollection<UserSkill>> GetAllAsync()
        {
            return await context.UserSkills.ToListAsync();
        }

        public async Task<UserSkill> GetUserSkillByUserIdAndSkillId(string userId, int skillId)
        {
            return await context.UserSkills.FirstOrDefaultAsync(us => us.UserID == userId && us.SkillID == skillId);
        }
        public async Task<UserSkill?> GetOfferedAsync(string userId, int skillId) =>
            await context.UserSkills.FirstOrDefaultAsync(us => us.UserID == userId && us.SkillID == skillId && us.WantedStatusId == 2);

        public async Task<UserSkill?> GetByIdForUserAsync(int id, string userId) 
            =>await context.UserSkills.FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);
    }
}
