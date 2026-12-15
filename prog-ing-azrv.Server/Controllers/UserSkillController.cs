using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Interfaces.Services;
using System.Security.Claims;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User,Admin")]
    public class UserSkillController : ControllerBase
    {
        private readonly IUserSkillService userSkillService;
        public UserSkillController(IUserSkillService userSkillService)
        {
            this.userSkillService = userSkillService;
        }

        private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            if (UserId is null) return Unauthorized();
            return Ok(await userSkillService.GetMineAsync(UserId));
        }

        [HttpGet("offers")]
        public async Task<IActionResult> GetMyOffers()
        {
            if (UserId is null) return Unauthorized();
            var offers = await userSkillService.GetMineAsync(UserId);
            return Ok(offers.Where(skill => skill.Status == 2));
        }

        [HttpPost("create")]
        public async Task<IActionResult> Add(AddUserSkillDTO dto)
        {
            if (UserId is null) return Unauthorized();

            var result = await userSkillService.AddAsync(UserId, dto);
            return result switch
            {
                UserSkillResult.Success => Created(),
                UserSkillResult.Duplicate => Conflict("You already have this skill on that list."),
                _ => BadRequest("Pick an existing skill, a valid status and a level from 1 to 3.")
            };
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remove(int id)
        {
            if (UserId is null) return Unauthorized();

            var result = await userSkillService.RemoveAsync(UserId, id);
            return result == UserSkillResult.Success ? NoContent() : NotFound();
        }
    }
}