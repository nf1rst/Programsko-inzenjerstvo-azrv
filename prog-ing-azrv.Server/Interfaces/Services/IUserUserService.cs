using prog_ing_azrv.Server.DTOs.UserUser;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IUserUserService
    {
        public Task<ICollection<UserUserDTO>> GetAllUserUserByUserIds(string userId);
    }
}
