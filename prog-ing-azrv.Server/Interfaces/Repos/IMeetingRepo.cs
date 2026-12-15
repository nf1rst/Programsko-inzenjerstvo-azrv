using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IMeetingRepo
    {
        Task<Meeting?> GetByIdWithDetailsAsync(int id);
        Task InsertAsync(Meeting meeting);
        Task<ICollection<Meeting>> GetForUserAsync(string userId);
    }
}
