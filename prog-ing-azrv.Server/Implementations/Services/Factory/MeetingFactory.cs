using prog_ing_azrv.Server.Interfaces.Services.Factory;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services.Factory
{
    public class MeetingFactory : IMeetingFactory
    {

        public Meeting CreateMeeting(MeetingRequest request)
        {
            return new Meeting()
            {
                MeetingRequestId = request.Id
            };
        }

        public MeetingRequest CreateRequest(string requesterID, int advertisementID)
        {
            return new MeetingRequest()
            {
                RequesterID = requesterID,
                AdvertisementID = advertisementID,
                MeetingRequestStatus = MeetingRequestStaus.Pending
            };
        }
    }
}
