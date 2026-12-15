using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface IAdvertisementService
    {
        Task<ICollection<AdDTO>> GetActiveAdsAsync(int? skillId=null, ExhangeMode? mode = null);
        Task<AdDTO> GetAdByIdAsync(int id);
        Task<AdDTO> CreateAdAsync(string userId, ManipulateAdDTO dto);
        Task DeleteAdAsync(int id);
    }
}
