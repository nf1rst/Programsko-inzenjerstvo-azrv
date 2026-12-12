using AutoMapper;
using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models.M2N;
using System.ComponentModel;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class UserSkillService : IUserSkillService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        public UserSkillService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        public async Task<List<UserSkillDTO>> GetMineAsync(string userId)
        {
            var names = (await uow.Skills.GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);
            var mine = await uow.UserSkills.GetUserSkillsByUserIdAsync(userId);

            return mine.Select(us => new UserSkillDTO
            {
                Id = us.Id,
                SkillId = us.SkillID,
                SkillName = names.GetValueOrDefault(us.SkillID, ""),
                Status = us.WantedStatusId,
                Level = us.SkillLevelID
            }).ToList();
        }

        public async Task<UserSkillResult> AddAsync(string userId, AddUserSkillDTO dto)
        {
            if (dto.Status is not (1 or 2) || dto.Level is < 1 or > 3 || !await uow.Skills.ExistsAsync(dto.SkillId))
                return UserSkillResult.Invalid;

            if (await uow.UserSkills.ExistsAsync(userId, dto.SkillId, dto.Status))
                return UserSkillResult.Duplicate;

            await uow.UserSkills.AddUserSkillAsync(new UserSkill
            {
                UserID = userId,
                SkillID = dto.SkillId,
                WantedStatusId = dto.Status,
                SkillLevelID = dto.Level
            });
            await uow.SaveChangesAsync();
            return UserSkillResult.Success;
        }

        public async Task<UserSkillResult> RemoveAsync(string userId, int userSkillId)
        {
            var userSkill = await uow.UserSkills.GetByIdForUserAsync(userSkillId, userId);
            if (userSkill is null) return UserSkillResult.NotFound;

            await uow.UserSkills.RemoveUserSkillAsync(userSkill);
            await uow.SaveChangesAsync();
            return UserSkillResult.Success;
        }
    }
}
