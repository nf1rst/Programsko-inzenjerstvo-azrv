using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using System.Runtime.InteropServices;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserSkillController : ControllerBase
    {
        private readonly IUserSkillService userSkillService;
        public UserSkillController(IUserSkillService userSkillService)
        {
            this.userSkillService = userSkillService;
        }

        [HttpGet("/{userId}")]
        public async Task<IActionResult> GetUserSkillsByUserId(string userId)
        {
            var result = await userSkillService.GetUserSkillByUserId(userId);
            if(result is null) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("/{userID}/skills/add")]
        public async Task<IActionResult> AddUserSkill(UserSkillDTO userSkillDto)
        {
            await userSkillService.AddUserSkillAsync(userSkillDto);
            return Created();
        }
        [HttpDelete("/{userId}/skills/delete")]
        public async Task<IActionResult> DeleteUserSkill(UserSkillDTO userSkillDto)
        {
            await userSkillService.RemoveUserSkill(userSkillDto);
            return NoContent();
        }
        [HttpPut("/{userId}/skills/{skillId}")]
        public async Task<IActionResult> UpdateUserSkill(UserSkillDTO userSkillDto)
        {
            return Ok();
        }
    }
}
