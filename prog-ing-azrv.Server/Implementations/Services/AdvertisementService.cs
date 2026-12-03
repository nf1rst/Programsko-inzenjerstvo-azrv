using AutoMapper;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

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
        public async Task<ICollection<AdDTO>> GetActiveAdsAsync(int? skillId=null, ExhangeMode? mode = null)
        {
            var ads = await uow.Advertisements.GetActiveAsync(skillId, mode);
            return mapper.Map<ICollection<AdDTO>>(ads);
        }
    }
}
