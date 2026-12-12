using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.DTOs.Profile;

namespace prog_ing_azrv.Server.DTOs.Dashboard
{
    public class DashboardDTO
    {
        public ProfileDTO? Profile{ get; set; }
        public ICollection<MeetingRequestDTO> SentMeetingRequests { get; set; } = new List<MeetingRequestDTO>();
        public ICollection<MeetingRequestDTO> ReceivedMeetingRequests { get; set; } = new List<MeetingRequestDTO>();
        public ICollection<MeetingDTO> Meetings { get; set; } = new List<MeetingDTO>();
    }
}
