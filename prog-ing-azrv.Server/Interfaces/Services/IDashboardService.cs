using prog_ing_azrv.Server.DTOs.Dashboard;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetDashboardByUserIdAsync(string userId);
    }
}
