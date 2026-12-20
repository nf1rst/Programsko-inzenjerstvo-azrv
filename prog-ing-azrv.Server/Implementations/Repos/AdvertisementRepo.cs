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

        public async Task<Advertisement> CreateAsync(Advertisement ad)
        {
            await context.Advertisement.AddAsync(ad);
            return ad; 
        }

        public Task DeleteAsync(Advertisement ad)
        {
            context.Advertisement.Remove(ad);
            return Task.CompletedTask;
        }

        public Task<List<Advertisement>> GetActiveAsync(int? skillId, ExhangeMode? mode)
        {
            var query = WithDetails()
                .Where(a => a.AdStatus == AdStatus.Active);

            if (skillId.HasValue) query = query.Where(a => a.UserSkill.SkillID == skillId.Value);
            if (mode.HasValue) query = query.Where(a => a.Mode == mode.Value);

            return query.OrderByDescending(a => a.CreatedAt).ToListAsync();
        }

        public async Task<Advertisement?> GetByIdWithDetailsAsync(int id)
        {
            return await WithDetails().FirstOrDefaultAsync(a => a.Id == id);
        }

        private IQueryable<Advertisement> WithDetails()
        {
            return context.Advertisement
                .Include(a => a.UserSkill).ThenInclude(us => us.User)
                .Include(a => a.UserSkill).ThenInclude(us => us.Skill).ThenInclude(s => s.SkillCategory)
                .Include(a => a.Location);
        }

        public async Task<Advertisement?> GetByIdAsync(int id)
        {
            return await context.Advertisement.FirstOrDefaultAsync(a=>a.Id == id);
        }

        public async Task<bool> IsActiveAsync(int adId)
        {
            var ad = await context.Advertisement.FirstOrDefaultAsync(a=>a.Id==adId);
            return ad.AdStatus==AdStatus.Active?true:false;
        }
    }
}
