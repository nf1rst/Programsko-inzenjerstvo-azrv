using AutoMapper;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Implementations.Services.Builder;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Rules;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System.Diagnostics;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        private readonly IEnumerable<IAdPublishingRule> publishingRules;
        public AdvertisementService(IUnitOfWork uow, IMapper mapper, IEnumerable<IAdPublishingRule> publishingRules)
        {
            this.uow = uow;
            this.mapper = mapper;
            this.publishingRules = publishingRules;
        }

        public async Task<AdDTO> CreateAdAsync(ManipulateAdDTO dto)
        {
            if (string.IsNullOrEmpty(dto.UserId)) throw new ArgumentException("UserId is required");

            // Lanac pravila: prvo pravilo koje odbije zaustavlja lanac.
            foreach (var rule in publishingRules)
            {
                await rule.CheckAsync(dto.UserId, dto);
            }

            UserSkill offered = await uow.UserSkills.GetOfferedAsync(dto.UserId, dto.SkillId)
                ?? throw new NoSuchInstanceException("The skill is not on your offer list");

            Advertisement ad = AdvertisementBuilder.For(offered)
                .WithMode(dto.Mode)
                .WithDescription(dto.Description)
                .AtLocation(dto.LocationId)
                .Build();

            await uow.Advertisements.CreateAsync(ad);
            await uow.SaveChangesAsync();

            var saved = await uow.Advertisements.GetByIdWithDetailsAsync(ad.Id);
            return mapper.Map<AdDTO>(saved ?? ad);
        }

        public async Task DeleteAdAsync(int id)
        {
            Advertisement ad = await uow.Advertisements.GetByIdAsync(id);
            if (ad is null) throw new NoSuchInstanceException($"No advertisement with id {id} found");
            await uow.Advertisements.DeleteAsync(ad);
            await uow.SaveChangesAsync();
        }

        public async Task<AdDTO> GetAdByIdAsync(int id)
        {
            Advertisement? ad = await uow.Advertisements.GetByIdWithDetailsAsync(id);
            if (ad is null) throw new NoSuchInstanceException($"No advertisement with id {id} found");
            return mapper.Map<AdDTO>(ad);
        }

        public async Task<ICollection<AdDTO>> GetActiveAdsAsync(int? skillId=null, ExhangeMode? mode = null)
        {
            var ads = await uow.Advertisements.GetActiveAsync(skillId, mode);
            return mapper.Map<ICollection<AdDTO>>(ads);
        }
    }
}
