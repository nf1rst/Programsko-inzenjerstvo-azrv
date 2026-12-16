using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Interfaces.Services.Facade;
using System.Security.Claims;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
    public class AdvertisementController : ControllerBase
    {
        private readonly IAdvertisementService advertisementService;
        private readonly IAdPublishingFacade publishingFacade;
        private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        public AdvertisementController(IAdvertisementService advertisementService, IAdPublishingFacade publishingFacade)
        {
            this.advertisementService= advertisementService;
            this.publishingFacade = publishingFacade;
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
        [HttpGet("create-options")]
        public async Task<IActionResult> GetCreateOptions()
        {
            if (UserId is null) return Unauthorized();
            return Ok(await publishingFacade.GetCreateOptionsAsync(UserId));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAd(ManipulateAdDTO dto)
        {
            if (UserId is null) return Unauthorized();
            var ad = await publishingFacade.PublishAsync(UserId, dto);
            return CreatedAtAction(nameof(GetById), new { id = ad.Id }, ad);
        }
        [HttpDelete("/delete/{id}")]
        public async Task<IActionResult> DeleteAd([FromQuery]int id)
        {
            await advertisementService.DeleteAdAsync(id);
            return NoContent();
        }
    }
}
