using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService dashboardService;
        public DashboardController(IDashboardService dashboardService)
        {
            this.dashboardService= dashboardService;
        }
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetDashboard(string userId)
        {
            var dashboard = await dashboardService.GetDashboardByUserIdAsync(userId);
            return Ok(dashboard);
        }
    }
}
