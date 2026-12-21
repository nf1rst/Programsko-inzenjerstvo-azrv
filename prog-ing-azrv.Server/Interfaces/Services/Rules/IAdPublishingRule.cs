using prog_ing_azrv.Server.DTOs.Advertisements;

namespace prog_ing_azrv.Server.Interfaces.Services.Rules
{
    public interface IAdPublishingRule
    {
        Task CheckAsync(string userId, ManipulateAdDTO dto);
    }
}
