using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IAdvertisementRepo
    {
        Task<List<Advertisement>> GetActiveAsync(int? skillId, ExhangeMode? mode);
    }
}
