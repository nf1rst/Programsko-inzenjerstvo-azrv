using prog_ing_azrv.Server.DTOs.Location;

namespace prog_ing_azrv.Server.Interfaces.Services
{
    public interface ILocationService
    {
        Task<ICollection<LocationDTO>> GetAllLocations();
        Task<LocationDTO> GetLocationById(int id);
        Task<LocationDTO> GetLocationByName(string name);
        Task CreateLocation(LocationDTO locationDTO);
        Task DeleteLocation(int id);
        Task UpdateLocation(int id, LocationDTO location);
    }
}
