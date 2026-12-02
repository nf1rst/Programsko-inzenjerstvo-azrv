using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUserUserRepo
    {
        Task<ICollection<UserUser>> GetUserUserByUserIds(string userId);
        Task<List<string>> GetFriendIdsAsync(string userId);
    }
}
