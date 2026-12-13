using prog_ing_azrv.Server.DTOs.Reviews;

public enum ReviewResult { Success, NotFound, Forbidden, NotFinished, Duplicate, Invalid }

public interface IMeetingReviewService
{
    Task<ReviewResult> CreateReviewAsync(string userId, ManipulateMeetingReviewDTO dto);
    Task<List<MeetingReviewDTO>> GetAboutUserAsync(string userId);
    Task<ReviewResult> DeleteReviewAsync(string userId, bool isAdmin, int reviewId);
    Task<ICollection<MeetingReviewDTO>> GetAllMeetings();
    Task<MeetingReviewDTO> GetMeetingReviewById(int id);
}