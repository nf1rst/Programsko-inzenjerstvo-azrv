using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUserRepo
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByUserIdAsync(string userId);
        Task InsertUserAsync(User user);
        Task DeleteUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task<List<User>> GetByIdsAsync(List<string> ids);
        Task<User?> GetByIdAsync(string id);
        Task<bool> UpdateBioAsync(string id, string? bio);
        Task<ICollection<User>> GetAllAsync();
    }

}
