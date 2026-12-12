using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.Interfaces.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using static prog_ing_azrv.Server.Interfaces.Services.IProfileService;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController(IProfileService profileService) : ControllerBase
{
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public record BioRequest([MaxLength(500)] string? Bio);
    public record SkillRequest(int SkillId, int Status, int Level);

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        if (UserId is null) return Unauthorized();
        var profile = await profileService.GetProfileAsync(UserId);
        return profile is null ? Unauthorized() : Ok(profile);
    }

    [HttpGet("catalog")]
    public async Task<IActionResult> Catalog() => Ok(await profileService.GetCatalogAsync());

    [HttpPut("bio")]
    public async Task<IActionResult> UpdateBio(BioRequest request)
    {
        if (UserId is null) return Unauthorized();
        var ok = await profileService.UpdateBioAsync(UserId, request.Bio);
        return ok ? NoContent() : NotFound();
    }

    [HttpPost("skills")]
    public async Task<IActionResult> AddSkill(SkillRequest request)
    {
        if (UserId is null) return Unauthorized();
        var result = await profileService.AddSkillAsync(UserId, request.SkillId, request.Status, request.Level);
        return result switch
        {
            AddSkillResult.Added => NoContent(),
            AddSkillResult.Duplicate => Conflict("Vještina već postoji na ovom popisu."),
            _ => BadRequest("Odaberi postojeću vještinu i razinu.")
        };
    }

    [HttpDelete("skills/{id:int}")]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        if (UserId is null) return Unauthorized();
        return await profileService.RemoveSkillAsync(UserId, id) ? NoContent() : NotFound();
    }
}