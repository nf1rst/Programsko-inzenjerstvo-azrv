using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface ISkillRepo
    {
        Task InsertSkillAsync(Skill skill);
        Task DeleteSkillAsync(Skill skill);
        Task<ICollection<Skill>> GetAllSkillsWithCategoriesAsync();
        Task<Skill> GetSkillWithDetailsByNameAsync(string name);
        Task<List<Skill>> GetAllAsyncAsync();
        Task<bool> ExistsAsync(int id);
        Task<Skill?> GetByIdAsync(int id);
        Task<bool> NameExists(string name);
        Task<bool> CategoryExistsAsync(int categoryId);
    }
}
