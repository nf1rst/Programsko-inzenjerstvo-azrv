using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.Models;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "User, Admin")]
public class MeetingReviewController : ControllerBase
{
    private readonly IMeetingReviewService meetingReviewService;
    public MeetingReviewController(IMeetingReviewService meetingReviewService)
    { this.meetingReviewService = meetingReviewService; }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier); 

    [HttpPost("create")]
    public async Task<IActionResult> Create(ManipulateMeetingReviewDTO dto)
    {
        if (UserId is null) return Unauthorized();
        return await meetingReviewService.CreateReviewAsync(UserId, dto) switch
        {
            ReviewResult.Success => Created(),
            ReviewResult.NotFound => NotFound("Meeting not found."),
            ReviewResult.Forbidden => StatusCode(403, "You can only review meetings you took part in."),
            ReviewResult.NotFinished => Conflict("The meeting must be finished before it can be reviewed."),
            ReviewResult.Duplicate => Conflict("You have already reviewed this meeting."),
            _ => BadRequest("Grade must be between 1 and 5.")
        };
    }

    [HttpGet("about/{userId}")]
    public async Task<IActionResult> About(string userId) =>
        Ok(await meetingReviewService.GetAboutUserAsync(userId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await meetingReviewService.GetMeetingReviewById(id));

    [Authorize(Roles = "Admin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAll() =>
        Ok(await meetingReviewService.GetAllMeetings());

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (UserId is null) return Unauthorized();
        return await meetingReviewService.DeleteReviewAsync(UserId, User.IsInRole("Admin"), id) switch
        {
            ReviewResult.Success => NoContent(),
            ReviewResult.NotFound => NotFound(),
            _ => StatusCode(403, "You can only delete your own reviews.")
        };
    }
}