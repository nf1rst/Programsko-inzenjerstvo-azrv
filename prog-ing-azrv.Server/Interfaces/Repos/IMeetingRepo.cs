using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IMeetingRepo
    {
        Task InsertAsync(Meeting meeting);
        Task<ICollection<Meeting>> GetForUserAsync(string userId);
    }
}
