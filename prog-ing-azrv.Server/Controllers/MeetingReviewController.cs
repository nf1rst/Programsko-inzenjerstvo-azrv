using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
    public class MeetingReviewController : ControllerBase
    {
        private readonly IMeetingReviewService meetingReviewService;
        public MeetingReviewController(IMeetingReviewService meetingReviewService   )
        {
            this.meetingReviewService = meetingReviewService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllMeetingReviews()
        {
            var meetingReviews = await meetingReviewService.GetAllMeetings();
            return Ok(meetingReviews);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMeetingReviewById(int id)
        {
            var meetingReview = await meetingReviewService.GetMeetingReviewById(id);
            return Ok(meetingReview);
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateMeetingReview(MeetingReviewDTO dto)
        {
            await meetingReviewService.CreateMeetingReview(dto);
            return Created();
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteMeetingReview(int id)
        {
            await meetingReviewService.DeleteMeetingReview(id);
            return NoContent();
        }
    }
}
