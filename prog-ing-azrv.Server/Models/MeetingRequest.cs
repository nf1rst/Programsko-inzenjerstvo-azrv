namespace prog_ing_azrv.Server.Models
{
    public enum MeetingRequestStaus { Pending = 1, Accepted = 2, Declined = 3 }
    public class MeetingRequest
    {
        public int Id{ get; set; }
        public Advertisement Advertisement { get; set; } = null!;
        public int AdvertisementID{ get; set; }
        public string RequesterID { get; set; } = String.Empty;
        public User Requester { get; set; } = null!;
        public MeetingRequestStaus MeetingRequestStatus { get; set; } = MeetingRequestStaus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
