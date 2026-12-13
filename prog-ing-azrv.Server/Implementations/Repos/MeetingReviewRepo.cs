using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class MeetingReviewRepo : IMeetingReviewRepo
    {
        private readonly AzrvContext context;
        public MeetingReviewRepo(AzrvContext context)
        {
            this.context = context;
        }
        public Task DeleteMeetingAsync(MeetingReview meetingReview)
        {
             context.MeetingReviews.Remove(meetingReview);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(int meetingId, string reviewerId) =>
            context.Set<MeetingReview>().AnyAsync(r => r.MeetingId == meetingId && r.ReviewerID == reviewerId);

        public Task<List<MeetingReview>> GetAboutUserAsync(string userId) =>
            context.Set<MeetingReview>().AsNoTracking()
                .Include(r => r.Reviewer)
                .Where(r => r.ReviewedUserID == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

        public async Task<ICollection<MeetingReview>> GetAllMeetingsAsync()
        {
            return await context.MeetingReviews.ToListAsync();
        }

        public async Task<MeetingReview?> GetMeetingByIdAsync(int id)
        {
            return await context.MeetingReviews.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task InsertMeetingAsync(MeetingReview meetingReview)
        {
           await context.MeetingReviews.AddAsync(meetingReview);
        }
    }
}
