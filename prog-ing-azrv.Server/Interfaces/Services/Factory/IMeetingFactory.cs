using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Services.Factory
{
    public interface IMeetingFactory
    {
        MeetingRequest CreateRequest(string requesterID, int advertisementID);
        Meeting CreateMeeting(MeetingRequest request);
    }
}
