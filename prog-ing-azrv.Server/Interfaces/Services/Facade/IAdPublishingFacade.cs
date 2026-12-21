using prog_ing_azrv.Server.DTOs.Advertisements;

namespace prog_ing_azrv.Server.Interfaces.Services.Facade
{
    public interface IAdPublishingFacade
    {
        Task<AdCreateOptionsDTO> GetCreateOptionsAsync(string userId);
        Task<AdDTO> PublishAsync(string userId, ManipulateAdDTO dto);
    }
}
