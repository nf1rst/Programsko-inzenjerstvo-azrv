using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IUserSkillService
    {
        Task<ICollection<UserSkillDTO>> GetUserSkillByUserId(string userId);
        Task AddUserSkillAsync(UserSkillDTO userSkillDTO);
        Task RemoveUserSkill(UserSkillDTO userSKillDto);
        Task UpdateUserSkillAsync(UserSkillDTO userSkillDTO);
    }
}
