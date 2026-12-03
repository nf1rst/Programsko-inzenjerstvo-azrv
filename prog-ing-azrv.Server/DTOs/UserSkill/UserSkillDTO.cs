using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.Enums;

namespace prog_ing_azrv.Server.DTOs.UserSkill
{
    public class UserSkillDTO
    {
        public int Id { get; set; }
        public int SkillId { get; set; }
        public string SkillName { get; set; } = "";
        public int Status { get; set; }
        public int Level { get; set; }
    }
}
