using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUserRepo
    {
        Task<User> GetUserByUsername(string username);
        Task<User> GetUserByUserId(string userId);
        Task InsertUser(User user);
        Task DeleteUser(User user);
        Task UpdateUser(User user);
        Task<List<User>> GetByIdsAsync(List<string> ids);
        Task<User?> GetByIdAsync(string id);
        Task<bool> UpdateBioAsync(string id, string? bio);
    }

}
