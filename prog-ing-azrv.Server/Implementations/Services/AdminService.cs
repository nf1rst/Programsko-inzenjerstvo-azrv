using prog_ing_azrv.Server.DTOs.Admin;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class AdminService:IAdminService
    {
        private readonly IUnitOfWork uow;
        public AdminService(IUnitOfWork uow)
        {
         this.uow=uow;   
        }

        public async Task<ICollection<AdminUserOverviewDTO>> GetAllUserProfilesAsync()
        {
            var users = await uow.Users.GetAllAsync();
            var skillNames = (await uow.Skills.GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);
            var userSkills = (await uow.UserSkills.GetAllAsync()).ToLookup(us => us.UserID);

            return users.Select(u => new AdminUserOverviewDTO()
            {
                Id=u.Id,
                UserName=u.UserName,
                Email=u.Email,
                Bio=u.Bio,
                Skills = userSkills[u.Id].Select(us => new AdminUserSkillDTO(){
                    SkillName=skillNames.GetValueOrDefault(us.SkillID, ""),
                    Status=us.WantedStatusId,
                    Level=us.SkillLevelID
                }).ToList()
            }).ToList();
        }
    }
}
