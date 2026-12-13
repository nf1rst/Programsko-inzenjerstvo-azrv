namespace prog_ing_azrv.Server.DTOs.Reviews
{
    public class MeetingReviewDTO
    {
        public int Id { get; set; }
        public int MeetingId { get; set; }
        public string ReviewerName { get; set; } = "";
        public int Grade { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
