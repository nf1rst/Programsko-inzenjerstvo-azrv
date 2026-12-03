using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Skills;
using prog_ing_azrv.Server.Interfaces.Services;
using System.Reflection.Metadata.Ecma335;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles ="User, Admin")]
    public class SkillController : ControllerBase
    {
        private readonly ISkillService SkillService;
        public SkillController(ISkillService SkillService)
        {
            this.SkillService = SkillService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllSkills()
        {
            return Ok(await SkillService.GetAllSkillsAsync());
        }
        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            var cookie = Request.Cookies[".AspNetCore.Identity.Application"];
            if (cookie != null)
            {
                return Ok($"You are now logged into the application. You cookie: {cookie}");
            }
            return Unauthorized($"You do not have access to this you need a cookie. Your cookie: {cookie}");
        }

        [Authorize(Roles ="Admin")]
        [HttpPost("admin")]
        public async Task<IActionResult> CreateSkill(ManipulateSkillDTO dto)
        {
            var result = await SkillService.CreateSkillAsync(dto);

            switch (result)
            {
                case (CreateSkillResult.Created):
                    return Created();
                case (CreateSkillResult.Duplicate):
                    return Conflict();
                default:
                    return BadRequest();
            }
        }

        [Authorize(Roles ="Admin")]
        [HttpDelete("admin/{id:int}")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            return await SkillService.DeleteSkillByIdAsync(id) ? NoContent() : NotFound();
        }
        
    }
}
