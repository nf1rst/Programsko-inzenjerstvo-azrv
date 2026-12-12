namespace prog_ing_azrv.Server.Models
{
    public class MeetingReview
    {
        public int Id{ get; set; }
        public int Grade{ get; set; }
        public string? Description { get; set; } = String.Empty;
        public Meeting Meeting{ get; set; }
        public int MeetingId{ get; set; }
    }
}
