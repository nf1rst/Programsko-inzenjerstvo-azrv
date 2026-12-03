using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public enum UserSkillResult { Success, Invalid, Duplicate, NotFound }
    public interface IUserSkillService
    {
        Task<List<UserSkillDTO>> GetMineAsync(string userId);
        Task<UserSkillResult> AddAsync(string userId, AddUserSkillDTO dto);
        Task<UserSkillResult> RemoveAsync(string userId, int userSkillId);
    }
}
