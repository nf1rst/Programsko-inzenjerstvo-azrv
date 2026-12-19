using NSubstitute;
using NSubstitute.ExceptionExtensions;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.DTOs.Profile;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class DashboardServiceTest
    {
        private readonly IProfileService profileService = Substitute.For<IProfileService>();
        private readonly IMeetingService meetingService = Substitute.For<IMeetingService>();
        private readonly DashboardService dashboardService;
        public DashboardServiceTest()
        {
            dashboardService = new DashboardService(profileService, meetingService);
        }

        [Fact]
        public async Task GetDashboardByUserIdAsync_AggregatesAllSources()
        {
            var profile = new ProfileDTO { UserName = "marko" };
            var sent = new List<MeetingRequestDTO> { new() };
            var received = new List<MeetingRequestDTO> { new(), new() };
            var meetings = new List<MeetingDTO> { new() };

            profileService.GetProfileAsync("u1").Returns(profile);
            meetingService.GetSentAsync("u1").Returns(sent);
            meetingService.GetReceivedAsync("u1").Returns(received);
            meetingService.GetMeetingsAsync("u1").Returns(meetings);

            var result = await dashboardService.GetDashboardByUserIdAsync("u1");

            Assert.Same(profile, result.Profile);
            Assert.Same(sent, result.SentMeetingRequests);
            Assert.Same(received, result.ReceivedMeetingRequests);
            Assert.Same(meetings, result.Meetings);
        }
        [Fact]
        public async Task GetDashboardByUserIdAsync_PassesSameUserIdToEveryService()
        {
            await dashboardService.GetDashboardByUserIdAsync("u42");

            await profileService.Received(1).GetProfileAsync("u42");
            await meetingService.Received(1).GetSentAsync("u42");
            await meetingService.Received(1).GetReceivedAsync("u42");
            await meetingService.Received(1).GetMeetingsAsync("u42");
        }

        [Fact]
        public async Task GetDashboardByUserIdAsync_ProfileNotFound_ProfileIsNullButRestIsPopulated()
        {
            var meetings = new List<MeetingDTO> { new() };
            profileService.GetProfileAsync("u1").Returns(Task.FromResult<ProfileDTO?>(null));
            meetingService.GetMeetingsAsync("u1").Returns(meetings);

            var result = await dashboardService.GetDashboardByUserIdAsync("u1");

            Assert.Null(result.Profile);
            Assert.Same(meetings, result.Meetings);
        }
        [Fact]
        public async Task GetDashboardByUserIdAsync_ProfileServiceThrows_PropagatesException()
        {
            profileService.GetProfileAsync("bad")
                .ThrowsAsync(new ArgumentException("invalid"));

            await Assert.ThrowsAsync<ArgumentException>(() => dashboardService.GetDashboardByUserIdAsync("bad"));
        }

        [Fact]
        public async Task GetDashboardByUserIdAsync_MeetingServiceThrows_PropagatesException()
        {
            meetingService.GetSentAsync("u1").ThrowsAsync(new InvalidOperationException("boom"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => dashboardService.GetDashboardByUserIdAsync("u1"));
        }
    }
}
