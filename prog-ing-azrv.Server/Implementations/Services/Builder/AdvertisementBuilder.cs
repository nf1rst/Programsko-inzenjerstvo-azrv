using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Implementations.Services.Builder
{
    // Builder (kreacijski obrazac): oglas se slaže korak po korak, a Build() na kraju
    // provjeri pravila među poljima prije nego objekt uopće nastane.
    public sealed class AdvertisementBuilder
    {
        public const int MaxDescriptionLength = 500;

        private readonly UserSkill userSkill;
        private ExhangeMode mode = ExhangeMode.OnSite;
        private string description = string.Empty;
        private int locationId;

        // Obavezni dio (vještina iz profila) ide u konstruktor, ostalo su koraci.
        private AdvertisementBuilder(UserSkill userSkill)
        {
            this.userSkill = userSkill;
        }

        public static AdvertisementBuilder For(UserSkill userSkill) => new(userSkill);

        public AdvertisementBuilder WithMode(ExhangeMode mode)
        {
            this.mode = mode;
            return this;
        }

        public AdvertisementBuilder WithDescription(string? description)
        {
            this.description = description?.Trim() ?? string.Empty;
            return this;
        }

        public AdvertisementBuilder AtLocation(int locationId)
        {
            this.locationId = locationId;
            return this;
        }

        public Advertisement Build()
        {
            if (!Enum.IsDefined(mode))
                throw new InvalidOperationException("Exchange mode must be OnSite or Remote.");
            if (locationId <= 0)
                throw new InvalidOperationException("Pick a location for the ad.");
            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Description can have at most {MaxDescriptionLength} characters.");

            return new Advertisement
            {
                UserSkillId = userSkill.Id,
                Mode = mode,
                Description = description,
                LocationId = locationId,
                AdStatus = AdStatus.Active,
                IsActive = true
            };
        }
    }
}
