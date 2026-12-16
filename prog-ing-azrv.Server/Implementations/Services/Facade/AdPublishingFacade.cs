using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Facade;

namespace prog_ing_azrv.Server.Implementations.Services.Facade
{
    // Facade (strukturni obrazac): jedna ulazna točka za scenarij "objavi oglas".
    // Orkestrira tri servisa, a podsustavi i dalje rade posao i ostaju dostupni.
    public class AdPublishingFacade : IAdPublishingFacade
    {
        private const int OfferedStatusId = 2;

        private readonly IUserSkillService userSkills;
        private readonly ILocationService locations;
        private readonly IAdvertisementService advertisements;

        public AdPublishingFacade(IUserSkillService userSkills, ILocationService locations, IAdvertisementService advertisements)
        {
            this.userSkills = userSkills;
            this.locations = locations;
            this.advertisements = advertisements;
        }

        public async Task<AdCreateOptionsDTO> GetCreateOptionsAsync(string userId)
        {
            var mine = await userSkills.GetMineAsync(userId);
            return new AdCreateOptionsDTO
            {
                OfferedSkills = mine
                    .Where(s => s.Status == OfferedStatusId)
                    .Select(s => new OfferedSkillDTO { SkillId = s.SkillId, SkillName = s.SkillName, Level = s.Level })
                    .ToList(),
                Locations = (await locations.GetAllLocations()).ToList()
            };
        }

        public Task<AdDTO> PublishAsync(string userId, ManipulateAdDTO dto)
        {
            // Oglas se uvijek objavljuje u ime prijavljenog korisnika, nikad onoga iz tijela zahtjeva.
            dto.UserId = userId;
            return advertisements.CreateAdAsync(dto);
        }
    }
}
