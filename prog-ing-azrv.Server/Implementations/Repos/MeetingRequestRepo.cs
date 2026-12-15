using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class MeetingRequestRepo:IMeetingRequestRepo
    {
        private readonly AzrvContext context;
        private IQueryable<MeetingRequest> WithDetails() => context.MeetingRequests
            .Include(r => r.Requester)
            .Include(r => r.Advertisement)
            .Include(r => r.Advertisement)
                .ThenInclude(a => a.UserSkill)
                    .ThenInclude(us => us.Skill)
            .Include(r => r.Advertisement)
                .ThenInclude(a => a.UserSkill)
                    .ThenInclude(us => us.User);
        public MeetingRequestRepo(AzrvContext context)
        {
            this.context = context;
        }
        

        public async Task<MeetingRequest?> GetByIdAsync(int id)
        {
            return await WithDetails().FirstOrDefaultAsync(mr => mr.Id == id);
        }

        public async Task<ICollection<MeetingRequest>> GetReceivedAsync(string ownerId)
        {
            return await WithDetails().Where(r=>r.Advertisement.UserSkill.UserID== ownerId)
                .OrderByDescending(r=>r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ICollection<MeetingRequest>> GetSentAsync(string requesterId)
        {
            return await WithDetails().Where(r => r.RequesterID == requesterId)
                .OrderByDescending(r=>r.CreatedAt)
                .ToListAsync();
        }

        public async Task InsertAsync(MeetingRequest meetingRequest)
        {
            await context.MeetingRequests.AddAsync(meetingRequest);
        }

        public async Task<bool> PedingExistsAsync(string requesterId, int advertisementId)
        {
            return await context.MeetingRequests.AnyAsync(r => r.RequesterID == requesterId && r.AdvertisementID == advertisementId && r.MeetingRequestStatus == MeetingRequestStaus.Pending);
        }
    }
}
