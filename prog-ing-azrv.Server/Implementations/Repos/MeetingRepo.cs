using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class MeetingRepo : IMeetingRepo
    {
        private readonly AzrvContext context;
        public MeetingRepo(AzrvContext context)
        {
            this.context = context;
        }

        public async Task<Meeting?> GetByIdWithDetailsAsync(int id)
        {
            return await context.Meetings
                .Include(m => m.MeetingRequest)
                    .ThenInclude(mr => mr.Advertisement)
                    .ThenInclude(a => a.UserSkill)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<ICollection<Meeting>> GetForUserAsync(string userId)
        {
            return await context.Meetings
                .Include(m => m.MeetingRequest).ThenInclude(mr => mr.Requester)
                .Include(m => m.MeetingRequest).ThenInclude(mr => mr.Advertisement).ThenInclude(a => a.UserSkill).ThenInclude(us => us.User)
                .Include(m => m.MeetingRequest).ThenInclude(mr => mr.Advertisement).ThenInclude(a => a.UserSkill).ThenInclude(us => us.Skill)
                .Where(m => m.MeetingRequest.RequesterID == userId || m.MeetingRequest.Advertisement.UserSkill.UserID == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task InsertAsync(Meeting meeting)
        {
            await context.Meetings.AddAsync(meeting);
        }
    }
}
