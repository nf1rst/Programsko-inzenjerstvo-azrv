using System.ComponentModel.DataAnnotations;

namespace prog_ing_azrv.Server.DTOs.Reviews
{
    public class ManipulateMeetingReviewDTO
    {
        public int MeetingId { get; set; }
        [Range(1, 5)] public int Grade { get; set; }
        [MaxLength(500)] public string? Description { get; set; }
    }
}
