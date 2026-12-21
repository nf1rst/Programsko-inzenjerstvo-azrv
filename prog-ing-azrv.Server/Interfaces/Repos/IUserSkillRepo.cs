using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUserSkillRepo
    {
        Task<ICollection<UserSkill>> GetUserSkillsByUserIdAsync(string userId);
        Task AddUserSkillAsync(UserSkill userSkill);
        Task RemoveUserSkillAsync(UserSkill userSkill);
        Task<bool> ExistsAsync(string userId, int skillId, int status);
        Task AddAsync(UserSkill userSkill);
        Task<bool> DeleteAsync(int id, string userId);
        Task UpdateUserSkillAsync(UserSkill userSKill);
        Task<ICollection<UserSkill>> GetAllAsync();
        Task<UserSkill> GetUserSkillByUserIdAndSkillId(string userId, int skillId);
        Task<UserSkill?> GetByIdForUserAsync(int id, string userId);
        Task<UserSkill?> GetOfferedAsync(string userId, int skillId);

    }
}
