using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IAdvertisementRepo
    {
        Task<List<Advertisement>> GetActiveAsync(int? skillId, ExhangeMode? mode);
        Task<Advertisement?> CreateAsync(Advertisement ad);
        Task DeleteAsync(Advertisement ad);
        Task<Advertisement?> GetByIdAsync(int id);
        Task<Advertisement?> GetByIdWithDetailsAsync(int id);
        Task<bool> IsActiveAsync(int adId);
    }
}
