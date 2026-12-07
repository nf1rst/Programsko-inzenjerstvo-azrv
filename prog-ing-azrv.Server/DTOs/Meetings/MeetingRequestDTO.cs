namespace prog_ing_azrv.Server.DTOs.Meetings
{
    public class MeetingRequestDTO
    {
        public int Id { get; set; }
        public int AdId { get; set; }
        public string SkillName { get; set; } = "";
        public string Mode { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public string RequesterName { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
