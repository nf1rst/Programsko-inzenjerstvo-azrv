using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.DTOs.Advertisements
{
    public class ManipulateAdDTO
    {
        public int SkillId{ get; set; }
        public ExhangeMode Mode{ get; set; }
        public string? Description{ get; set; }
        public int LocationId{ get; set; }
    }
}
