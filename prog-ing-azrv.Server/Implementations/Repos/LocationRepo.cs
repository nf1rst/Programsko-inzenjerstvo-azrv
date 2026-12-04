using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Repos
{
    public class LocationRepo : ILocationRepo
    {
        private readonly AzrvContext context;
        public LocationRepo(AzrvContext context)
        {
            this.context= context;
        }
        public Task DeleteAsync(Location location)
        {
            context.Location.Remove(location);
            return Task.CompletedTask;
        }

        public async Task<ICollection<Location>> GetAllLocationsAsync()
        {
            return await context.Location.ToListAsync();
        }

        public async Task<Location> GetLocationByIdAsync(int id)
        {
            return await context.Location.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Location> GetLocationByNameAsync(string name)
        {
            return await context.Location.FirstOrDefaultAsync(l => l.Address == name);
        }

        public async Task InsertAsync(Location location)
        {
            await context.Location.AddAsync(location);
        }

        public  Task UpdateAsync(Location location)
        {
            context.Location.Update(location);
            return Task.CompletedTask;
        }
    }
}
