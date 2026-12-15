using prog_ing_azrv.Server.Models.Enums;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Models
{
    public enum ExhangeMode { OnSite=1, Remote=2}
    public enum AdStatus { Active=1, Paused=2, Inactive=3, Closed=4}
    public enum RequestStatus{ Pending=1, Accepted=2, Rejected=3 }
    public class Advertisement
    {
        public int Id{ get; set; }
        public string Description { get; set; } = String.Empty;
        public ExhangeMode Mode{ get; set; }
        public UserSkill UserSkill{ get; set; }
        public int UserSkillId{ get; set; }
        public AdStatus AdStatus{ get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public  RequestStatus RequestStatus{ get; set; }
        public Location Location{ get; set; }
        public int LocationId{ get; set; }
        public ICollection<MeetingRequest> Requests{ get; set; }
        public bool IsActive { get; set; } 
    }
}
