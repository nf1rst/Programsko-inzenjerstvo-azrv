using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IMeetingRequestRepo
    {
        Task InsertAsync(MeetingRequest meetingRequest);
        Task<MeetingRequest?> GetByIdAsync(int id);
        Task<bool> PedingExistsAsync(string requesterId, int advertisementId);
        Task<ICollection<MeetingRequest>> GetSentAsync(string requesterId);
        Task<ICollection<MeetingRequest>> GetReceivedAsync(string ownerId);
    }
}
