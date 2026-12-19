using prog_ing_azrv.Server.DTOs.Profile;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models.M2N;

public class ProfileService(
    IUserRepo userRepo,
    ISkillRepo skillRepo,
    IUserSkillRepo userSkillRepo,
    IUserUserRepo friendRepo) : IProfileService
{
    public async Task<ProfileDTO?> GetProfileAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("UserID value invalid, plase enter userID");
        var user = await userRepo.GetByIdAsync(userId);
        if (user is null) return null;

        var skillNames = (await skillRepo.GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);
        var userSkills = await userSkillRepo.GetUserSkillsByUserIdAsync(userId);

        var friendIds = await friendRepo.GetFriendIdsAsyncAsync(userId);
        var friends = await userRepo.GetByIdsAsync(friendIds);

        return new ProfileDTO
        {
            UserName = user.UserName ?? "",
            Bio = user.Bio,
            Skills = userSkills.Select(s => new ProfileSkillDTO
            {
                Id = s.Id,
                Name = skillNames.GetValueOrDefault(s.SkillID, ""),
                Status = s.WantedStatusId,
                Level = s.SkillLevelID
            }).ToList(),
            Friends = friends.Select(f => new FriendDTO { Id = f.Id, Name = f.UserName ?? "" }).ToList()
        };
    }

    public async Task<List<SkillDTO>> GetCatalogAsync()
    {
        var skills = await skillRepo.GetAllAsync();
        return skills.Select(s => new SkillDTO { Id = s.Id, Name = s.Name }).ToList();
    }

    public Task<bool> UpdateBioAsync(string userId, string? bio) =>
        userRepo.UpdateBioAsync(userId, bio);

    public async Task<AddSkillResult> AddSkillAsync(string userId, int skillId, int status, int level)
    {
        if (status is not (1 or 2) || level is < 1 or > 3 || !await skillRepo.ExistsAsync(skillId))
            return AddSkillResult.Invalid;

        if (await userSkillRepo.ExistsAsync(userId, skillId, status))
            return AddSkillResult.Duplicate;

        await userSkillRepo.AddAsync(new UserSkill
        {
            UserID = userId,
            SkillID = skillId,
            WantedStatusId = status,
            SkillLevelID = level
        });
        return AddSkillResult.Added;
    }

    public Task<bool> RemoveSkillAsync(string userId, int userSkillId) =>
        userSkillRepo.DeleteAsync(userSkillId, userId);
}