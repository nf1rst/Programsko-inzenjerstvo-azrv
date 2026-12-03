using prog_ing_azrv.Server.DTOs.Skills;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public enum CreateSkillResult { Created, Duplicate, InvalidCategory }
    public interface ISkillService
    {
        Task<ICollection<SkillDTO>> GetAllSkillsAsync();
        Task InsertSkillAsync(SkillDTO skillDTO);
        Task<CreateSkillResult> CreateSkillAsync(ManipulateSkillDTO dto);
        Task<bool> DeleteSkillByIdAsync(int id);
    }
}
