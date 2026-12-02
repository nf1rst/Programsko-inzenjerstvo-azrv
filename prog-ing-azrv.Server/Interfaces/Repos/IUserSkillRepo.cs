using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUserSkillRepo
    {
        Task<ICollection<UserSkill>> GetUserSkillByUserId(string userId);
        Task AddUserSkill(UserSkill userSkill);
        Task RemoveUserSkill(UserSkill userSkill);
        Task<List<UserSkill>> GetByUserIdAsync(string userId);
        Task<bool> ExistsAsync(string userId, int skillId, int status);
        Task AddAsync(UserSkill userSkill);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
