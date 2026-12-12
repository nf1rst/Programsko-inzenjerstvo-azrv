namespace prog_ing_azrv.Server.Models
{
    public class Meeting
    {
        public int Id{ get; set; }
        public MeetingRequest MeetingRequest{ get; set; }
        public  int MeetingRequestId{ get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<MeetingReview> MeetingReviews{ get; set; }
    }
}
