using AutoMapper;
using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using System.Data;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class AdvertisementRepo : IAdvertisementRepo
    {
        private readonly AzrvContext context;
        private readonly IMapper mapper;
        public AdvertisementRepo(AzrvContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }
        public Task<List<Advertisement>> GetActiveAsync(int? skillId, ExhangeMode? mode)
        {
            var query= context.Advertisement
                .Include(a => a.UserSkill)
                .Where(a => a.AdStatus == AdStatus.Active);

            if (skillId.HasValue) query = query.Where(a => a.UserSkill.SkillID == skillId.Value);
            if (mode.HasValue) query = query.Where(a => a.Mode == mode.Value);

            return query.OrderByDescending(a => a.CreatedAt).ToListAsync();
        }
    }
}
