namespace prog_ing_azrv.Server.DTOs.Advertisements
{
    public class AdDTO
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string UserName { get; set; } = "";
        public int SkillId { get; set; }
        public string SkillName { get; set; } = "";
        public string? CategoryName { get; set; }
        public string Mode { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Location { get; set; } = String.Empty;
    }
}
