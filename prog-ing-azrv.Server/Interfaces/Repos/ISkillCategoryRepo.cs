using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface ISkillCategoryRepo
    {
        Task<ICollection<SkillCategory>> GetAllAsync();
        Task<SkillCategory?> GetByIdAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<bool> HasSkillsAsync(int id);
        Task InsertAsync(SkillCategory category);
        Task DeleteAsync(SkillCategory category);
    }
}
