using prog_ing_azrv.Server.DTOs.Profile;

namespace prog_ing_azrv.Server.Interfaces.Services
{

        public enum AddSkillResult { Added, Invalid, Duplicate }
        public interface IProfileService
        {
            Task<ProfileDTO?> GetProfileAsync(string userId);
            Task<List<SkillDTO>> GetCatalogAsync();
            Task<bool> UpdateBioAsync(string userId, string? bio);
            Task<AddSkillResult> AddSkillAsync(string userId, int skillId, int status, int level);
            Task<bool> RemoveSkillAsync(string userId, int userSkillId);
        }
}
