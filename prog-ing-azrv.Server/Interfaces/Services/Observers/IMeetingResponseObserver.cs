using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Services.Observers
{
    public interface IMeetingResponseObserver
    {
        Task OnRespondedAsync(MeetingRequest request, bool accepted);
    }
}
