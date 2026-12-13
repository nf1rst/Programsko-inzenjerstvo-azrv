using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using System.Security.Claims;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
    public class MeetingController : ControllerBase
    {
        private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private readonly IMeetingService meetingService;
        public MeetingController(IMeetingService meetingService)
        {
            this.meetingService=meetingService;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestMeeting(CreateMeetingRequestDTO dto)
        {
            if (UserId is null) return Unauthorized();

            var result = await meetingService.CreateRequestAsync(UserId, dto.AdId);
            return result switch
            {
                MeetingResult.Success => Created(),
                MeetingResult.Duplicate => Conflict("You already have a pending request for this ad."),
                MeetingResult.Invalid => BadRequest("This ad is not active."),
                _ => BadRequest()
            };
        }
        [HttpPost("{id:int}/finish")]
        public async Task<IActionResult> Finish(int id)
        {
            if (UserId is null) return Unauthorized();
            return await meetingService.FinishAsync(UserId, id) switch
            {
                MeetingResult.Success => NoContent(),
                MeetingResult.NotFound => NotFound(),
                MeetingResult.Forbidden => StatusCode(403, "Only the two participants can finish this meeting."),
                _ => Conflict("This meeting is already finished.")
            };
        }

        [HttpGet("requests/sent")]
        public async Task<IActionResult> Sent()
        {
            if (UserId is null) return Unauthorized();
            return Ok(await meetingService.GetSentAsync(UserId));
        }

        [HttpGet("requests/received")]
        public async Task<IActionResult> Received()
        {
            return Ok(await meetingService.GetReceivedAsync(UserId));
        }

        [HttpPost("requests/{id:int}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            return await Respond(id, true);
        }


        [HttpPost("requests/{id:int}/decline")]
        public async Task<IActionResult> Decline(int id)
        {
            return await Respond(id, false);
        }

        [HttpGet("mine")]
        public async Task<IActionResult> Mine()
        {
            return Ok(await meetingService.GetMeetingsAsync(UserId));
        }

        private async Task<IActionResult> Respond(int requestId, bool accept)
        {
            if (UserId is null) return Unauthorized();
            return await meetingService.RespondAsync(UserId, requestId, accept) switch
            {
                MeetingResult.Success => NoContent(),
                MeetingResult.NotFound => NotFound(),
                MeetingResult.Forbidden => StatusCode(403, "Only the owner of the ad can answer this request."),
                MeetingResult.Invalid => Conflict("This ad is no longer active."),
                _ => Conflict("This request has already been answered.")
            };
        }
        
    }
}
