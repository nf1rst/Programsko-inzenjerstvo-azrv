using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IMeetingReviewRepo
    {
        Task<ICollection<MeetingReview>> GetAllMeetingsAsync();
        Task<MeetingReview?> GetMeetingByIdAsync(int id);
        Task DeleteMeetingAsync(MeetingReview meeting);
        Task InsertMeetingAsync(MeetingReview meeting);
        Task<bool> ExistsAsync(int meetingId, string reviewerId);
        Task<List<MeetingReview>> GetAboutUserAsync(string userId);
    }
}
