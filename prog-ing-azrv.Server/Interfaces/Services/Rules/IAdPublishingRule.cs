using prog_ing_azrv.Server.DTOs.Advertisements;

namespace prog_ing_azrv.Server.Interfaces.Services.Rules
{
    // Jedna karika lanca pravila objave oglasa.
    // Ako pravilo prolazi, lanac nastavlja; ako ne, baci iznimku koja zaustavlja lanac.
    public interface IAdPublishingRule
    {
        Task CheckAsync(string userId, ManipulateAdDTO dto);
    }
}
