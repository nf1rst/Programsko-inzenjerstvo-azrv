using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class UserRepo : IUserRepo
    {
        private readonly AzrvContext context;
        public UserRepo(AzrvContext context)
        {
            this.context = context;
        }

        public Task DeleteUserAsync(User user)
        {
            context.Remove(user);
            return Task.CompletedTask;
        }

        public async Task<User> GetUserByUserIdAsync(string userId)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await context.Users.FirstOrDefaultAsync(u=>u.UserName==username);
        }

        public async Task InsertUserAsync(User user)
        {
            await context.Users.AddAsync(user);
        }

        public Task UpdateUserAsync(User user)
        {
            context.Users.Update(user);
            return Task.CompletedTask;
        }
        public Task<List<User>> GetByIdsAsync(List<string> ids) => context.Users.AsNoTracking().Where(u => ids.Contains(u.Id)).ToListAsync();

        public Task<User?> GetByIdAsync(string id) => context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

        public async Task<bool> UpdateBioAsync(string id, string? bio)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user is null) return false;
            user.Bio = bio;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<ICollection<User>> GetAllAsync()
        {
            return await context.Users.OrderBy(u => u.UserName).ToListAsync();
        }
    }
}
