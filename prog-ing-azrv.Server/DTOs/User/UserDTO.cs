using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.DTOs.UserUser;

namespace prog_ing_azrv.Server.DTOs.User
{
    public class UserDTO
    {
        public string Username{ get; set; }
        public string Bio{ get; set; }
        public ICollection<UserUserDTO> FriendShips{ get; set; }
        public ICollection<UserSkillDTO> Skills{ get; set; }
    }
}
