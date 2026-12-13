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

        public async Task DeleteMeetingReview(int id)
        {
            var meetingReview = await uow.MeetingReviews.GetMeetingByIdAsync(id);
            if (meetingReview is null) throw new NoSuchInstanceException($"There is no meeting review with id {id}");
            await uow.MeetingReviews.DeleteMeetingAsync(meetingReview);
            await uow.SaveChangesAsync();
        }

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
