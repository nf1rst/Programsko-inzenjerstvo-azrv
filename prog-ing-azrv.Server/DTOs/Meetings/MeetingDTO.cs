namespace prog_ing_azrv.Server.DTOs.Meetings
{
    public class MeetingDTO
    {
        public int Id { get; set; }
        public string SkillName { get; set; } = "";
        public string Mode { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public string RequesterName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string MeetingStatus { get; set; } = "";
    }
}
