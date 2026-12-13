using prog_ing_azrv.Server.Interfaces.Services.Observers;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services.Observer
{
    public class CloseAdOnAcceptObserver : IMeetingResponseObserver
    {
        public Task OnRespondedAsync(MeetingRequest request, bool accepted)
        {
            if (accepted)
            {
                request.Advertisement.IsActive = false;
                request.Advertisement.AdStatus = AdStatus.Closed;
            }
            return Task.CompletedTask;
        }
    }
}
