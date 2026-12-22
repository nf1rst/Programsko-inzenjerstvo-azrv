using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Integration
{
    public class MeetingFlowTests:IntegrationTestBase
    {
        private async Task <int> CreateAdAsync()
        {
            var (skillId, locationId) = await SeedWorldAsync();
            var ad = await RunAsync(sp => sp.GetRequiredService<IAdvertisementService>().CreateAdAsync(new ManipulateAdDTO { UserId="owner", SkillId=skillId, LocationId=locationId, Description="x", Mode=ExhangeMode.OnSite}));
            return ad.Id;
        }
        private Task<MeetingResult> Request(string user, int adId) =>
                  RunAsync(sp => sp.GetRequiredService<IMeetingService>().CreateRequestAsync(user, adId));
        private Task<MeetingResult> Respond(string owner, int requestId, bool accept) =>
                RunAsync(sp => sp.GetRequiredService<IMeetingService>().RespondAsync(owner, requestId, accept));

        private Task<int> FirstRequestId() =>
                QueryAsync(ctx => ctx.MeetingRequests.Select(r => r.Id).SingleAsync());
        private Task<int> FirstMeetingId() =>
                QueryAsync(ctx => ctx.Meetings.Select(m => m.Id).SingleAsync());

        [Fact]
        public async Task Request_IsVisibleToBothParties()
        {
            var adId = await CreateAdAsync();

            Assert.Equal(MeetingResult.Success, await Request("requester", adId));

            var sent = await RunAsync(sp => sp.GetRequiredService<IMeetingService>().GetSentAsync("requester"));
            var received = await RunAsync(sp => sp.GetRequiredService<IMeetingService>().GetReceivedAsync("owner"));
            Assert.Single(sent);
            Assert.Single(received);
        }
        [Fact]
        public async Task Request_SecondPendingRequest_IsDuplicate()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);

            Assert.Equal(MeetingResult.Duplicate, await Request("requester", adId));
            Assert.Equal(1, await QueryAsync(ctx => ctx.MeetingRequests.CountAsync()));
        }
        [Fact]
        public async Task Accept_CreatesMeeting_NotifiesObserver_AndUpdatesStatus()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            var requestId = await FirstRequestId();

            var result = await Respond("owner", requestId, accept: true);

            Assert.Equal(MeetingResult.Success, result);
            Assert.Equal(1, await QueryAsync(ctx => ctx.Meetings.CountAsync()));
            var status = await QueryAsync(ctx => ctx.MeetingRequests.Select(r => r.MeetingRequestStatus).SingleAsync());
            Assert.Equal(MeetingRequestStaus.Accepted, status);
            await observer.Received(1).OnRespondedAsync(Arg.Any<MeetingRequest>(), true);
        }
        [Fact]
        public async Task Decline_CreatesNoMeeting_ButStillNotifiesObserver()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            var requestId = await FirstRequestId();

            Assert.Equal(MeetingResult.Success, await Respond("owner", requestId, accept: false));

            Assert.Equal(0, await QueryAsync(ctx => ctx.Meetings.CountAsync()));
            await observer.Received(1).OnRespondedAsync(Arg.Any<MeetingRequest>(), false);
        }
        [Fact]
        public async Task Respond_ByNonOwner_IsForbidden_AndChangesNothing()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            var requestId = await FirstRequestId();

            Assert.Equal(MeetingResult.Forbidden, await Respond("stranger", requestId, true));

            var status = await QueryAsync(ctx => ctx.MeetingRequests.Select(r => r.MeetingRequestStatus).SingleAsync());
            Assert.Equal(MeetingRequestStaus.Pending, status);
            await observer.DidNotReceiveWithAnyArgs().OnRespondedAsync(default!, default);
        }
        [Fact]
        public async Task Respond_Twice_SecondIsAlreadyHandled()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            var requestId = await FirstRequestId();
            await Respond("owner", requestId, true);

            Assert.Equal(MeetingResult.AlreadyHandled, await Respond("owner", requestId, true));
            Assert.Equal(1, await QueryAsync(ctx => ctx.Meetings.CountAsync()));
        }
        [Fact]
        public async Task Review_BeforeMeetingIsFinished_IsRejected()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            await Respond("owner", await FirstRequestId(), true);
            var meetingId = await FirstMeetingId();

            var result = await RunAsync(sp => sp.GetRequiredService<IMeetingReviewService>()
                .CreateReviewAsync("requester", new ManipulateMeetingReviewDTO { MeetingId = meetingId, Grade = 5 }));

            Assert.Equal(ReviewResult.NotFinished, result);
            Assert.Equal(0, await QueryAsync(ctx => ctx.MeetingReviews.CountAsync()));
        }
        [Fact]
        public async Task FullLifecycle_BothPartiesReviewEachOther_ThenDuplicateIsRejected()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            await Respond("owner", await FirstRequestId(), true);
            var meetingId = await FirstMeetingId();

            Assert.Equal(MeetingResult.Success,
                await RunAsync(sp => sp.GetRequiredService<IMeetingService>().FinishAsync("requester", meetingId)));

            Task<ReviewResult> Review(string user, int grade) => RunAsync(sp =>
                sp.GetRequiredService<IMeetingReviewService>().CreateReviewAsync(user,
                    new ManipulateMeetingReviewDTO { MeetingId = meetingId, Grade = grade, Description = "ok" }));

            Assert.Equal(ReviewResult.Success, await Review("requester", 5));
            Assert.Equal(ReviewResult.Success, await Review("owner", 4));
            Assert.Equal(ReviewResult.Duplicate, await Review("requester", 1));
            Assert.Equal(ReviewResult.Forbidden, await Review("stranger", 3));

            var aboutOwner = await RunAsync(sp => sp.GetRequiredService<IMeetingReviewService>().GetAboutUserAsync("owner"));
            var review = Assert.Single(aboutOwner);
            Assert.Equal(5, review.Grade);
            Assert.Equal("requester", review.ReviewerName);
        }
        [Fact]
        public async Task Finish_ByStranger_IsForbidden_ThenSecondFinishIsAlreadyHandled()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            await Respond("owner", await FirstRequestId(), true);
            var meetingId = await FirstMeetingId();
            Task<MeetingResult> Finish(string u) =>
                RunAsync(sp => sp.GetRequiredService<IMeetingService>().FinishAsync(u, meetingId));

            Assert.Equal(MeetingResult.Forbidden, await Finish("stranger"));
            Assert.Equal(MeetingResult.Success, await Finish("owner"));
            Assert.Equal(MeetingResult.AlreadyHandled, await Finish("requester"));
        }
        [Fact]
        public async Task Dashboard_AggregatesProfileRequestsAndMeetings()
        {
            var adId = await CreateAdAsync();
            await Request("requester", adId);
            await Respond("owner", await FirstRequestId(), true);

            var dashboard = await RunAsync(sp => sp.GetRequiredService<IDashboardService>().GetDashboardByUserIdAsync("owner"));

            Assert.Equal("owner", dashboard.Profile!.UserName);
            Assert.Single(dashboard.ReceivedMeetingRequests);
            Assert.Empty(dashboard.SentMeetingRequests);
            Assert.Single(dashboard.Meetings);
        }
    }
}
