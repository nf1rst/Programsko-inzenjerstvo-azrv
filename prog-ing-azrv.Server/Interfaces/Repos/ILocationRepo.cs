using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface ILocationRepo
    {
        Task<ICollection<Location>> GetAllLocationsAsync();
        Task<Location> GetLocationByIdAsync(int id);
        Task<Location> GetLocationByNameAsync(string name);
        Task InsertAsync(Location location);
        Task DeleteAsync(Location location);
        Task UpdateAsync(Location location);
    }
}
