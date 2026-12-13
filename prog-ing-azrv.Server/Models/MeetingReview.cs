namespace prog_ing_azrv.Server.Models
{
    public class MeetingReview
    {
        public int Id { get; set; }
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;
        public string ReviewerID { get; set; } = "";
        public User Reviewer { get; set; } = null!;
        public string ReviewedUserID { get; set; } = "";
        public User ReviewedUser { get; set; } = null!;
        public int Grade { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}