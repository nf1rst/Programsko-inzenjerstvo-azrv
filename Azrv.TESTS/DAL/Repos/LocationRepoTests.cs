using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class LocationRepoTests
    {
        [Fact]
        public async Task InsertAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();

            await new LocationRepo(ctx).InsertAsync(new Location { Address = "Ilica 89" });
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.Location);
        }
        [Fact]
        public async Task GetAllLocationsAsync_ReturnsAll()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Location { Address = "a" }, new Location { Address = "b" });

            Assert.Equal(2, (await new LocationRepo(ctx).GetAllLocationsAsync()).Count);
        }
        [Fact]
        public async Task GetLocationByIdAsync_FoundAndMissing()
        {
            using var ctx = Db.Create();
            var loc = new Location { Address = "a" };
            await ctx.SeedAsync(loc);
            var repo = new LocationRepo(ctx);

            Assert.NotNull(await repo.GetLocationByIdAsync(loc.Id));
            Assert.Null(await repo.GetLocationByIdAsync(999));
        }
        [Fact]
        public async Task GetLocationByNameAsync_MatchesOnAddress()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Location { Address = "Ilica 1", Description = "cafe" });
            var repo = new LocationRepo(ctx);

            Assert.NotNull(await repo.GetLocationByNameAsync("Ilica 1"));
            Assert.Null(await repo.GetLocationByNameAsync("cafe"));
        }
        [Fact]
        public async Task UpdateAsync_PersistsChanges()
        {
            using var ctx = Db.Create();
            var loc = new Location { Address = "old" };
            await ctx.SeedAsync(loc);
            var repo = new LocationRepo(ctx);

            var found = await repo.GetLocationByIdAsync(loc.Id);
            found!.Address = "new";
            await repo.UpdateAsync(found);
            await ctx.SaveChangesAsync();
            ctx.ChangeTracker.Clear();

            Assert.Equal("new", (await repo.GetLocationByIdAsync(loc.Id))!.Address);
        }
        [Fact]
        public async Task DeleteAsync_RemovesAfterSave()
        {
            using var ctx = Db.Create();
            var loc = new Location { Address = "a" };
            await ctx.SeedAsync(loc);
            var repo = new LocationRepo(ctx);

            await repo.DeleteAsync((await repo.GetLocationByIdAsync(loc.Id))!);
            await ctx.SaveChangesAsync();

            Assert.Empty(ctx.Location);
        }
    }
}
