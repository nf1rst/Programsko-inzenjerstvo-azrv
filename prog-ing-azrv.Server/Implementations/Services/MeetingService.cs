using AutoMapper;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Factory;
using prog_ing_azrv.Server.Interfaces.Services.Observers;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class MeetingService : IMeetingService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        private readonly IMeetingFactory meetingFactory;
        private readonly IEnumerable<IMeetingResponseObserver> observers;
        public MeetingService(IUnitOfWork uow, IMapper mapper, IMeetingFactory meetingFactory, IEnumerable<IMeetingResponseObserver> observers)
        {
            this.uow = uow;
            this.mapper = mapper;
            this.meetingFactory = meetingFactory;
            this.observers = observers;
        }
        public async Task<MeetingResult> CreateRequestAsync(string userId, int adId)
        {
            Advertisement ad = await uow.Advertisements.GetByIdAsync(adId);
            if (ad is null) throw new NoSuchInstanceException($"There is not ad with the with {adId}");
            if (!ad.IsActive) return MeetingResult.Invalid;
            if (await uow.MeetingRequests.PedingExistsAsync(userId, adId)) return MeetingResult.Duplicate;

            await uow.MeetingRequests.InsertAsync(meetingFactory.CreateRequest(userId, adId));
            await uow.SaveChangesAsync();
            return MeetingResult.Success;
        }

        public async Task<MeetingResult> FinishAsync(string userId, int meetingId)
        {
            var meeting = await uow.Meetings.GetByIdWithDetailsAsync(meetingId);
            if (meeting is null) return MeetingResult.NotFound;

            var requesterId = meeting.MeetingRequest.RequesterID;
            var ownerId = meeting.MeetingRequest.Advertisement.UserSkill.UserID;
            if (userId != requesterId && userId != ownerId) return MeetingResult.Forbidden;
            if (meeting.MeetingStatus == MeetingStatus.Done) return MeetingResult.AlreadyHandled;

            meeting.MeetingStatus = MeetingStatus.Done;
            await uow.SaveChangesAsync();
            return MeetingResult.Success;
        }

        public async Task<ICollection<MeetingDTO>> GetMeetingsAsync(string userId)
        {
            var meetingsDTOs = (await uow.Meetings.GetForUserAsync(userId)).Select(m => new MeetingDTO
            {
                Id = m.Id,
                SkillName = m.MeetingRequest.Advertisement.UserSkill.Skill.Name,
                Mode = m.MeetingRequest.Advertisement.Mode.ToString(),
                OwnerName = m.MeetingRequest.Advertisement.UserSkill.User.UserName,
                RequesterName = m.MeetingRequest.Requester.UserName,
                CreatedAt = m.CreatedAt,
                MeetingStatus = m.MeetingStatus.ToString()
            }).ToList();
            return meetingsDTOs;
        }

        public async Task<ICollection<MeetingRequestDTO>> GetReceivedAsync(string userId)
        {
            var mr = await uow.MeetingRequests.GetReceivedAsync(userId);
            return mapper.Map<ICollection<MeetingRequestDTO>>(mr);
        }

        public async Task<ICollection<MeetingRequestDTO>> GetSentAsync(string userId)
        {
            var mr=  await uow.MeetingRequests.GetSentAsync(userId);
            return mapper.Map<ICollection<MeetingRequestDTO>>(mr);
        }

        public async Task<MeetingResult> RespondAsync(string ownerId, int requestId, bool accept)
        {
            var request =await uow.MeetingRequests.GetByIdAsync(requestId);
            if (request is null) return MeetingResult.NotFound;
            if (request.Advertisement.UserSkill.UserID != ownerId) return MeetingResult.Forbidden;
            if (request.MeetingRequestStatus != MeetingRequestStaus.Pending) return MeetingResult.AlreadyHandled;
            if (accept && !request.Advertisement.IsActive) return MeetingResult.Invalid;

            if (accept)
            {
                request.MeetingRequestStatus= MeetingRequestStaus.Accepted;
                await uow.Meetings.InsertAsync(meetingFactory.CreateMeeting(request));
            }
            else
            {
                request.MeetingRequestStatus= MeetingRequestStaus.Declined;
            }

            foreach(var o in observers)
            {
                await o.OnRespondedAsync(request, accept);
            }
            await uow.SaveChangesAsync();
            return MeetingResult.Success;
        }
    }
}
