using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.DTOs.Advertisements
{
    public class ManipulateAdDTO
    {
        public string? UserId { get; set; }   // postavlja se iz prijave, vrijednost iz tijela se ignorira
        public int SkillId{ get; set; }
        public ExhangeMode Mode{ get; set; }
        public string? Description{ get; set; }
        public int LocationId{ get; set; }
    }
}
