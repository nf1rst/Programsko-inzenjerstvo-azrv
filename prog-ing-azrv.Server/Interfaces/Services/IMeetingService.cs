using prog_ing_azrv.Server.DTOs.Meetings;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public enum MeetingResult { Success, NotFound, Invalid, Duplicate, Forbidden, AlreadyHandled }
    public interface IMeetingService
    {
        Task<MeetingResult> FinishAsync(string userId, int meetingId);
        Task<MeetingResult> CreateRequestAsync(string userId, int adId);
        Task<ICollection<MeetingRequestDTO>> GetSentAsync(string userId);
        Task<ICollection<MeetingRequestDTO>> GetReceivedAsync(string userId);
        Task<MeetingResult> RespondAsync(string ownerId, int requestId, bool accept);
        Task<ICollection<MeetingDTO>> GetMeetingsAsync(string userId);
    }
}
