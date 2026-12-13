namespace prog_ing_azrv.Server.Models
{
    public enum MeetingStatus { Active = 1, Done = 2 }
    public class Meeting
    {
        public int Id{ get; set; }
        public MeetingRequest MeetingRequest{ get; set; }
        public  int MeetingRequestId{ get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public MeetingStatus MeetingStatus{ get; set; }=MeetingStatus.Active;
        public ICollection<MeetingReview> MeetingReviews{ get; set; }
    }
}
