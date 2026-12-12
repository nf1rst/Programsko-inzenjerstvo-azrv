namespace prog_ing_azrv.Server.DTOs.Profile;

public class SkillDTO { public int Id { get; set; } public string Name { get; set; } = ""; }
public class FriendDTO { public string Id { get; set; } = ""; public string Name { get; set; } = ""; }

public class ProfileSkillDTO
{
    public int Id { get; set; }            // UserSkill id, used for delete
    public string Name { get; set; } = "";
    public int Status { get; set; }        // 1 = wish, 2 = offer
    public int Level { get; set; }
}

public class ProfileDTO
{
    public string UserName { get; set; } = "";
    public string? Bio { get; set; }
    public List<ProfileSkillDTO> Skills { get; set; } = new();
    public List<FriendDTO> Friends { get; set; } = new();
}