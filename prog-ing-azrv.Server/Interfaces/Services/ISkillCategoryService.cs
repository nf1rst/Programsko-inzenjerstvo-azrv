using prog_ing_azrv.Server.DTOs.SkillCategory;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public enum CategoryResult { Success, NotFound, Duplicate, InUse }
    public interface ISkillCategoryService
    {
        Task<ICollection<SkillCategoryDTO>> GetAllAsync();
        Task<CategoryResult> CreateAsync(ManipulateSkillCategoryDTO dto);
        Task<CategoryResult> UpdateAsync(int id, ManipulateSkillCategoryDTO dto);
        Task<CategoryResult> DeleteAsync(int id);
    }
}
