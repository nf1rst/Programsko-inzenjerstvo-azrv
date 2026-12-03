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

        public async Task AddUserSkillAsync(UserSkillDTO userSkillDTO)
        {
            var user = await uow.Users.GetUserByUsernameAsync(userSkillDTO.UserUsername);
            var skill = await uow.Skills.GetSkillWithDetailsByNameAsync(userSkillDTO.SkillName);
            UserSkill userSkill = new UserSkill()
            {
                User = user,
                Skill = skill
            };
            await uow.UserSkills.AddUserSkillAsync(userSkill);
        }

        public async Task<ICollection<UserSkillDTO>> GetUserSkillByUserId(string userId)
        {
            ICollection<UserSkill> userSkills = await uow.UserSkills.GetUserSkillByUserIdAsync(userId);
            return mapper.Map<ICollection<UserSkillDTO>>(userSkills);
        }

        public Task RemoveUserSkill(UserSkillDTO userSKillDto)
        {
            return Task.CompletedTask;
        }

        public Task UpdateUserSkillAsync(UserSkillDTO userSkillDTO)
        {
            return Task.CompletedTask;
        }
    }
}
