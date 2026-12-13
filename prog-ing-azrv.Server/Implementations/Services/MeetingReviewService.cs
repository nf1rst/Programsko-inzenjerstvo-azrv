using AutoMapper;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class MeetingReviewService : IMeetingReviewService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        public MeetingReviewService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }
        public async Task CreateMeetingReview(MeetingReviewDTO meetingReviewDTO)
        {
            MeetingReview meetingReview = new MeetingReview()
            {
                Grade = meetingReviewDTO.Grade,
                Description = meetingReviewDTO.Description,
            };
            await uow.MeetingReviews.InsertMeetingAsync(meetingReview);
            await uow.SaveChangesAsync();

        }

        public async Task<ReviewResult> CreateReviewAsync(string userId, ManipulateMeetingReviewDTO dto)
        {
            if (dto.Grade is < 1 or > 5) return ReviewResult.Invalid;

            var meeting = await uow.Meetings.GetByIdWithDetailsAsync(dto.MeetingId);
            if (meeting is null) return ReviewResult.NotFound;

            var requesterId = meeting.MeetingRequest.RequesterID;
            var ownerId = meeting.MeetingRequest.Advertisement.UserSkill.UserID;

            if (userId != requesterId && userId != ownerId) return ReviewResult.Forbidden;
            if (meeting.MeetingStatus != MeetingStatus.Done) return ReviewResult.NotFinished;
            if (await uow.MeetingReviews.ExistsAsync(dto.MeetingId, userId)) return ReviewResult.Duplicate;

            await uow.MeetingReviews.InsertMeetingAsync(new MeetingReview
            {
                MeetingId = meeting.Id,
                ReviewerID = userId,
                ReviewedUserID = userId == requesterId ? ownerId : requesterId,
                Grade = dto.Grade,
                Description = dto.Description
            });
            await uow.SaveChangesAsync();
            return ReviewResult.Success;
        }

        public async Task DeleteMeetingReview(int id)
        {
            var meetingReview = await uow.MeetingReviews.GetMeetingByIdAsync(id);
            if (meetingReview is null) throw new NoSuchInstanceException($"There is no meeting review with id {id}");
            await uow.MeetingReviews.DeleteMeetingAsync(meetingReview);
            await uow.SaveChangesAsync();
        }

        public async Task<ReviewResult> DeleteReviewAsync(string userId, bool isAdmin, int reviewId)
        {
            var review = await uow.MeetingReviews.GetMeetingByIdAsync(reviewId);
            if (review is null) return ReviewResult.NotFound;
            if (review.ReviewerID != userId && !isAdmin) return ReviewResult.Forbidden;

            await uow.MeetingReviews.DeleteMeetingAsync(review);
            await uow.SaveChangesAsync();
            return ReviewResult.Success;
        }

        public async Task<List<MeetingReviewDTO>> GetAboutUserAsync(string userId) =>
            (await uow.MeetingReviews.GetAboutUserAsync(userId)).Select(r => new MeetingReviewDTO

            {
                Id = r.Id,
                MeetingId = r.MeetingId,
                ReviewerName = r.Reviewer.UserName ?? "",
                Grade = r.Grade,
                Description = r.Description,
                CreatedAt = r.CreatedAt
            }).ToList();

        public async Task<ICollection<MeetingReviewDTO>> GetAllMeetings()
        {
            var meetings = await uow.MeetingReviews.GetAllMeetingsAsync();
            return mapper.Map<ICollection<MeetingReviewDTO>>(meetings);
        }

        public async Task<MeetingReviewDTO> GetMeetingReviewById(int id)
        {
            var meetingReview = await uow.MeetingReviews.GetMeetingByIdAsync(id);
            return mapper.Map<MeetingReviewDTO>(meetingReview);
        }
    }
}
