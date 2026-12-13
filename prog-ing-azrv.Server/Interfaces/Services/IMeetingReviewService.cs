using prog_ing_azrv.Server.DTOs.Reviews;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IMeetingReviewService
    {
        Task<ICollection<MeetingReviewDTO>> GetAllMeetings();
        Task<MeetingReviewDTO> GetMeetingReviewById(int id);
        Task CreateMeetingReview(MeetingReviewDTO meetingReviewDTO);
        Task DeleteMeetingReview(int id);

    }
}
