using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services.Rules;

namespace prog_ing_azrv.Server.Implementations.Services.Rules
{
    // Odabrana lokacija mora postojati (inače bi spremanje palo na stranom ključu).
    public class LocationExistsRule : IAdPublishingRule
    {
        private readonly IUnitOfWork uow;

        public LocationExistsRule(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task CheckAsync(string userId, ManipulateAdDTO dto)
        {
            if (await uow.Locations.GetLocationByIdAsync(dto.LocationId) is null)
                throw new NoSuchInstanceException($"There is no location with id {dto.LocationId}");
        }
    }
}
