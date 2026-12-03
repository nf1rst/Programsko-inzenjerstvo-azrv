using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdvertisementController : ControllerBase
    {
        private readonly IAdvertisementService advertisementService;
        public AdvertisementController(IAdvertisementService advertisementService)
        {
            this.advertisementService= advertisementService;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var ads = await advertisementService.GetActiveAdsAsync();
            return Ok(ads);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery]int? skillId, [FromQuery]ExhangeMode mode)
        {
            var ads = await advertisementService.GetActiveAdsAsync(skillId, mode);
            return Ok(ads);
        }
    }
}
