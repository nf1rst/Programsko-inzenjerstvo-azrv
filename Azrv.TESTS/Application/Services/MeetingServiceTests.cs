using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Factory;
using prog_ing_azrv.Server.Interfaces.Services.Observers;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class MeetingServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly IMeetingFactory factory = Substitute.For<IMeetingFactory>();
        private readonly IAdvertisementRepo adRepo = Substitute.For<IAdvertisementRepo>();      // ADJUST
        private readonly IMeetingRepo meetingRepo = Substitute.For<IMeetingRepo>();             // ADJUST
        private readonly IMeetingRequestRepo requestRepo = Substitute.For<IMeetingRequestRepo>(); // ADJUST
        private readonly IMeetingResponseObserver observer1 = Substitute.For<IMeetingResponseObserver>();
        private readonly IMeetingResponseObserver observer2 = Substitute.For<IMeetingResponseObserver>();
        private readonly MeetingService meetingService;

        public MeetingServiceTests()
        {
            uow.Advertisements.Returns(adRepo);
            uow.Meetings.Returns(meetingRepo);
            uow.MeetingRequests.Returns(requestRepo);
            meetingService = new MeetingService(uow, mapper, factory, new[] { observer1, observer2 });
        }
        private static MeetingRequest BuildRequest(
            string ownerId = "owner",
            string requesterId = "requester",
            bool adActive = true,
            MeetingRequestStaus status = MeetingRequestStaus.Pending) => new()
        {
        RequesterID = requesterId,
        MeetingRequestStatus = status,
        Advertisement = new Advertisement
        {
            IsActive = adActive,
            UserSkill = new UserSkill { UserID = ownerId }
        }
        };
        [Fact]
        public async Task CreateRequestAsync_AdNotFound_Throws()
        {
            adRepo.GetByIdAsync(1).Returns(Task.FromResult<Advertisement?>(null));

            await Assert.ThrowsAsync<NoSuchInstanceException>(() => meetingService.CreateRequestAsync("u1", 1));

            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task CreateRequestAsync_InactiveAd_ReturnsInvalid()
        {
            adRepo.GetByIdAsync(1).Returns(new Advertisement { IsActive = false });

            var result = await meetingService.CreateRequestAsync("u1", 1);

            Assert.Equal(MeetingResult.Invalid, result);
            await requestRepo.DidNotReceiveWithAnyArgs().PedingExistsAsync(default!, default);
            await requestRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
        }

        [Fact]
        public async Task CreateRequestAsync_PendingAlreadyExists_ReturnsDuplicate()
        {
            adRepo.GetByIdAsync(1).Returns(new Advertisement { IsActive = true });
            requestRepo.PedingExistsAsync("u1", 1).Returns(true);

            var result = await meetingService.CreateRequestAsync("u1", 1);

            Assert.Equal(MeetingResult.Duplicate, result);
            await requestRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task CreateRequestAsync_Valid_InsertsFactoryRequestAndSaves()
        {
            var created = new MeetingRequest();
            adRepo.GetByIdAsync(1).Returns(new Advertisement { IsActive = true });
            requestRepo.PedingExistsAsync("u1", 1).Returns(false);
            factory.CreateRequest("u1", 1).Returns(created);

            var result = await meetingService.CreateRequestAsync("u1", 1);

            Assert.Equal(MeetingResult.Success, result);
            await requestRepo.Received(1).InsertAsync(created);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task FinishAsync_NotFound_ReturnsNotFound()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(Task.FromResult<Meeting?>(null));

            Assert.Equal(MeetingResult.NotFound, await meetingService.FinishAsync("u1", 7));
        }

        [Fact]
        public async Task FinishAsync_NotParticipant_ReturnsForbidden()
        {
            var meeting = new Meeting { MeetingRequest = BuildRequest(), MeetingStatus = MeetingStatus.Active }; 
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(meeting);

            var result = await meetingService.FinishAsync("stranger", 7);

            Assert.Equal(MeetingResult.Forbidden, result);
            Assert.NotEqual(MeetingStatus.Done, meeting.MeetingStatus);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task FinishAsync_AlreadyDone_ReturnsAlreadyHandled()
        {
            var meeting = new Meeting { MeetingRequest = BuildRequest(), MeetingStatus = MeetingStatus.Done };
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(meeting);

            var result = await meetingService.FinishAsync("requester", 7);

            Assert.Equal(MeetingResult.AlreadyHandled, result);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Theory]
        [InlineData("requester")]
        [InlineData("owner")]
        public async Task FinishAsync_ParticipantFinishes_SetsDoneAndSaves(string userId)
        {
            var meeting = new Meeting { MeetingRequest = BuildRequest(), MeetingStatus = MeetingStatus.Active };
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(meeting);

            var result = await meetingService.FinishAsync(userId, 7);

            Assert.Equal(MeetingResult.Success, result);
            Assert.Equal(MeetingStatus.Done, meeting.MeetingStatus);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task GetMeetingsAsync_MapsNestedFields()
        {
            var created = new DateTime(2026, 3, 4);
            var meeting = new Meeting
            {
                Id = 9,
                CreatedAt = created,
                MeetingStatus = MeetingStatus.Done,
                MeetingRequest = new MeetingRequest
                {
                    Requester = new User { UserName = "req" },
                    Advertisement = new Advertisement
                    {
                        Mode = default,
                        UserSkill = new UserSkill
                        {
                            Skill = new Skill { Name = "Guitar" },
                            User = new User { UserName = "own" }
                        }
                    }
                }
            };
            meetingRepo.GetForUserAsync("u1").Returns(new List<Meeting> { meeting });

            var result = await meetingService.GetMeetingsAsync("u1");

            var dto = Assert.Single(result);
            Assert.Equal(9, dto.Id);
            Assert.Equal("Guitar", dto.SkillName);
            Assert.Equal("own", dto.OwnerName);
            Assert.Equal("req", dto.RequesterName);
            Assert.Equal(created, dto.CreatedAt);
            Assert.Equal(default(ExhangeMode).ToString(), dto.Mode);
            Assert.Equal("Done", dto.MeetingStatus);
        }
        [Fact]
        public async Task GetMeetingsAsync_NoMeetings_ReturnsEmpty()
        {
            meetingRepo.GetForUserAsync("u1").Returns(new List<Meeting>());

            Assert.Empty(await meetingService.GetMeetingsAsync("u1"));
        }
        [Fact]
        public async Task GetReceivedAsync_ReturnsMappedRequests()
        {
            var entities = new List<MeetingRequest> { new() };
            var expected = new List<MeetingRequestDTO> { new() };
            requestRepo.GetReceivedAsync("u1").Returns(entities);
            mapper.Map<ICollection<MeetingRequestDTO>>(entities).Returns(expected);

            Assert.Same(expected, await meetingService.GetReceivedAsync("u1"));
        }

        [Fact]
        public async Task GetSentAsync_ReturnsMappedRequests()
        {
            var entities = new List<MeetingRequest> { new() };
            var expected = new List<MeetingRequestDTO> { new() };
            requestRepo.GetSentAsync("u1").Returns(entities);
            mapper.Map<ICollection<MeetingRequestDTO>>(entities).Returns(expected);

            Assert.Same(expected, await meetingService.GetSentAsync("u1"));
        }
        [Fact]
        public async Task RespondAsync_NotFound_ReturnsNotFound()
        {
            requestRepo.GetByIdAsync(5).Returns(Task.FromResult<MeetingRequest?>(null));

            Assert.Equal(MeetingResult.NotFound, await meetingService.RespondAsync("owner", 5, true));
        }

        [Fact]
        public async Task RespondAsync_NotOwner_ReturnsForbidden()
        {
            requestRepo.GetByIdAsync(5).Returns(BuildRequest());

            var result = await meetingService.RespondAsync("stranger", 5, true);

            Assert.Equal(MeetingResult.Forbidden, result);
            await observer1.DidNotReceiveWithAnyArgs().OnRespondedAsync(default!, default);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Theory]
        [InlineData(MeetingRequestStaus.Accepted)]
        [InlineData(MeetingRequestStaus.Declined)]
        public async Task RespondAsync_AlreadyHandled_ReturnsAlreadyHandled(MeetingRequestStaus status)
        {
            requestRepo.GetByIdAsync(5).Returns(BuildRequest(status: status));

            var result = await meetingService.RespondAsync("owner", 5, true);

            Assert.Equal(MeetingResult.AlreadyHandled, result);
            await meetingRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task RespondAsync_AcceptOnInactiveAd_ReturnsInvalid()
        {
            var request = BuildRequest(adActive: false);
            requestRepo.GetByIdAsync(5).Returns(request);

            var result = await meetingService.RespondAsync("owner", 5, true);

            Assert.Equal(MeetingResult.Invalid, result);
            Assert.Equal(MeetingRequestStaus.Pending, request.MeetingRequestStatus);
            await meetingRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task RespondAsync_Accept_SetsAcceptedCreatesMeetingNotifiesAndSaves()
        {
            var request = BuildRequest();
            var meeting = new Meeting();
            requestRepo.GetByIdAsync(5).Returns(request);
            factory.CreateMeeting(request).Returns(meeting);

            var result = await meetingService.RespondAsync("owner", 5, true);

            Assert.Equal(MeetingResult.Success, result);
            Assert.Equal(MeetingRequestStaus.Accepted, request.MeetingRequestStatus);
            await meetingRepo.Received(1).InsertAsync(meeting);
            await observer1.Received(1).OnRespondedAsync(request, true);
            await observer2.Received(1).OnRespondedAsync(request, true);
            await uow.Received(1).SaveChangesAsync();
        }

        [Fact]
        public async Task RespondAsync_Decline_SetsDeclinedNoMeetingButNotifiesAndSaves()
        {
            var request = BuildRequest();
            requestRepo.GetByIdAsync(5).Returns(request);

            var result = await meetingService.RespondAsync("owner", 5, false);

            Assert.Equal(MeetingResult.Success, result);
            Assert.Equal(MeetingRequestStaus.Declined, request.MeetingRequestStatus);
            factory.DidNotReceiveWithAnyArgs().CreateMeeting(default!);
            await meetingRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
            await observer1.Received(1).OnRespondedAsync(request, false);
            await observer2.Received(1).OnRespondedAsync(request, false);
            await uow.Received(1).SaveChangesAsync();
        }

        [Fact]
        public async Task RespondAsync_DeclineOnInactiveAd_StillSucceeds()
        {
            var request = BuildRequest(adActive: false);
            requestRepo.GetByIdAsync(5).Returns(request);

            var result = await meetingService.RespondAsync("owner", 5, false);

            Assert.Equal(MeetingResult.Success, result);
            Assert.Equal(MeetingRequestStaus.Declined, request.MeetingRequestStatus);
        }

        [Fact]
        public async Task RespondAsync_ObserversRunBeforeSave()
        {
            var request = BuildRequest();
            requestRepo.GetByIdAsync(5).Returns(request);
            factory.CreateMeeting(request).Returns(new Meeting());

            await meetingService.RespondAsync("owner", 5, true);

            Received.InOrder(() =>
            {
                observer1.OnRespondedAsync(request, true);
                observer2.OnRespondedAsync(request, true);
                uow.SaveChangesAsync();
            });
        }

        [Fact]
        public async Task RespondAsync_NoObservers_StillWorks()
        {
            var service = new MeetingService(uow, mapper, factory, Array.Empty<IMeetingResponseObserver>());
            requestRepo.GetByIdAsync(5).Returns(BuildRequest());

            Assert.Equal(MeetingResult.Success, await service.RespondAsync("owner", 5, false));
        }
    }
}
