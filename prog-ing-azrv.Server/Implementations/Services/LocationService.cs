using AutoMapper;
using prog_ing_azrv.Server.DTOs.Location;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork uow;
        private IMapper mapper;
        public LocationService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }
        public async Task CreateLocation(LocationDTO locationDTO)
        {
            Location location = new Location()
            {
                Address = locationDTO.Address,
                Description = locationDTO.Description,
            };
            await uow.Locations.InsertAsync(location);
            await uow.SaveChangesAsync();
        }

        public async Task DeleteLocation(int id)
        {
            Location location= await uow.Locations.GetLocationByIdAsync(id);
            if (location is null) throw new NoSuchInstanceException($"There us no location with id {id}");

            await uow.Locations.DeleteAsync(location);
            await uow.SaveChangesAsync();
        }

        public async Task<ICollection<LocationDTO>> GetAllLocations()
        {
            ICollection<Location> locations = await uow.Locations.GetAllLocationsAsync();
            return mapper.Map<ICollection<LocationDTO>>(locations);
        }

        public async Task<LocationDTO> GetLocationById(int id)
        {
            Location location = await uow.Locations.GetLocationByIdAsync(id);
            if (location is null) throw new NoSuchInstanceException($"No location with id {id} found");
            return mapper.Map<LocationDTO>(location);
        }

        public async Task<LocationDTO> GetLocationByName(string name)
        {
            Location location = await uow.Locations.GetLocationByNameAsync(name);
            if (location is null) throw new NoSuchInstanceException($"No location with name {name} found");
            return mapper.Map<LocationDTO>(location);
        }

        public async Task UpdateLocation(int id, LocationDTO location)
        {
            Location found = await uow.Locations.GetLocationByIdAsync(id);
            if(found is null)throw new NoSuchInstanceException($"There is not location with the id {id}");

            found.Description= location.Description;
            found.Address = location.Address;

            await uow.Locations.UpdateAsync(found);
            await uow.SaveChangesAsync();
        }
    }
}
