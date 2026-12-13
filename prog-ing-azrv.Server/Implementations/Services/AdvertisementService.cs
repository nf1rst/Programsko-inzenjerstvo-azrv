using AutoMapper;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System.Diagnostics;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        public AdvertisementService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        public async Task<AdDTO> CreateAdAsync(ManipulateAdDTO dto)
        {
            UserSkill userSkill = await uow.UserSkills.GetUserSkillByUserIdAndSkillId(dto.UserId, dto.SkillId);
            if (userSkill is null) throw new NoSuchInstanceException("No instance of userSkill was found");
            Advertisement ad = new Advertisement()
            {
                UserSkillId = userSkill.Id,
                AdStatus = AdStatus.Active,
                Description = dto.Description,
                Mode = dto.Mode,
                LocationId = dto.LocationId,
                IsActive = true
            };
            await uow.Advertisements.CreateAsync(ad);
            await uow.SaveChangesAsync();
            return mapper.Map<AdDTO>(ad);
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
