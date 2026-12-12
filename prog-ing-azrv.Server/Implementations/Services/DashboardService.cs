using prog_ing_azrv.Server.DTOs.Dashboard;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IProfileService profileService;
        private readonly IMeetingService meetingService;
        public DashboardService(IProfileService profileService, IMeetingService meetingService)
        {
            this.profileService= profileService;
            this.meetingService= meetingService;
        }
        public async Task<DashboardDTO> GetDashboardByUserIdAsync(string userId)
        {
            return new DashboardDTO()
            {
                Profile =await profileService.GetProfileAsync(userId),
                SentMeetingRequests =await meetingService.GetSentAsync(userId),
                ReceivedMeetingRequests = await meetingService.GetReceivedAsync(userId),
                Meetings=await meetingService.GetMeetingsAsync(userId)
            };
        }
    }
}
