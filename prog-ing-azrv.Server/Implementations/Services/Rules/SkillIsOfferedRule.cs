using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services.Rules;

namespace prog_ing_azrv.Server.Implementations.Services.Rules
{
    // Oglas se smije objaviti samo za vještinu iz vlastite liste ponude.
    public class SkillIsOfferedRule : IAdPublishingRule
    {
        private readonly IUnitOfWork uow;

        public SkillIsOfferedRule(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task CheckAsync(string userId, ManipulateAdDTO dto)
        {
            if (await uow.UserSkills.GetOfferedAsync(userId, dto.SkillId) is null)
                throw new NoSuchInstanceException("The skill is not on your offer list");
        }
    }
}
