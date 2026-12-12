using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Location;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService locationService;
        public LocationController(ILocationService locationsService)
        {
            this.locationService = locationsService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllLocations()
        {
            var locations = await locationService.GetAllLocations();
            return Ok(locations);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLocationById(int id)
        {
            var location = await locationService.GetLocationById(id);
            return Ok(location);
        }
        
        [HttpPost("create")]
        public async Task<IActionResult> CreateLocation(LocationDTO dto)
        {
            await locationService.CreateLocation(dto);
            return Created();
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            await locationService.DeleteLocation(id);
            return NoContent();
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLocation([FromQuery]int id, [FromBody] LocationDTO dto)
        {
            await locationService.UpdateLocation(id, dto);
            return Ok();
        }

    }
}
