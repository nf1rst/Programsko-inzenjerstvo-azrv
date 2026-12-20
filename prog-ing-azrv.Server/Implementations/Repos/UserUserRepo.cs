using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class UserUserRepo : IUserUserRepo
    {
        private readonly AzrvContext context;
        public UserUserRepo(AzrvContext context)
        {
            this.context = context;
        }
        public async Task<ICollection<UserUser>> GetUserUserByUserIdsAsync(string userId)
        {
            return await context.UserUser
                .Where(uu => uu.FirstUserID == userId|| uu.SecondUserID == userId)
                .ToListAsync();
        }
        public Task<List<string>> GetFriendIdsAsyncAsync(string userId) =>
         context.Set<UserUser>().AsNoTracking()
        .Where(uu=>uu.FirstUserID==userId  || uu.SecondUserID==userId)
         .Select(f=>f.FirstUserID==userId? f.SecondUserID:f.FirstUserID)
        .ToListAsync();
    }
}
