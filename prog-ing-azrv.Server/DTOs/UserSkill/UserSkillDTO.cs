using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.Enums;

namespace prog_ing_azrv.Server.DTOs.UserSkill
{
    public class UserSkillDTO
    {
        public int Id { get; set; }
        public string SkillName{ get; set; }
        public string UserUsername{ get; set; }
        public string SkillLevel{ get; set; }
        public string Status{ get; set; }
        public string WantedStatus { get; set; }
    }
}
