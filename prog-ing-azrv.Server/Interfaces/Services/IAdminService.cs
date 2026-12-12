using prog_ing_azrv.Server.DTOs.Admin;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IAdminService
    {
        Task<ICollection<AdminUserOverviewDTO>> GetAllUserProfilesAsync();
    }
}
