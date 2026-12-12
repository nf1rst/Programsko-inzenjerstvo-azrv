namespace prog_ing_azrv.Server.DTOs.Admin
{
    public class AdminUserOverviewDTO
    {
        public string Id { get; set; } = "";
        public string UserName { get; set; } = "";
        public string? Email { get; set; }
        public string? Bio { get; set; }
        public List<AdminUserSkillDTO> Skills { get; set; } = new();
    }
}
