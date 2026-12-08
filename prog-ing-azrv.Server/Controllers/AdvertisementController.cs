using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ad = await advertisementService.GetAdByIdAsync(id);
            return Ok(ad);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery]int? skillId, [FromQuery]ExhangeMode mode)
        {
            var ads = await advertisementService.GetActiveAdsAsync(skillId, mode);
            return Ok(ads);
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateAd(ManipulateAdDTO dto)
        {
            var ad = await advertisementService.CreateAdAsync(dto);
            return Created();
        }
        [HttpDelete("/delete/{id}")]
        public async Task<IActionResult> DeleteAd([FromQuery]int id)
        {
            await advertisementService.DeleteAdAsync(id);
            return NoContent();
        }
    }
}
