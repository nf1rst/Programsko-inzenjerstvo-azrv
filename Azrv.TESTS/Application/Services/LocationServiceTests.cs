using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Location;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class LocationServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly ILocationRepo locationRepo = Substitute.For<ILocationRepo>();
        private readonly LocationService locationService;

        public LocationServiceTests()
        {
            uow.Locations.Returns(locationRepo);
            locationService = new LocationService(uow, mapper);
        }
        [Fact]
        public async Task CreateLocation_InsertsLocationAndSaves()
        {
            await locationService.CreateLocation(new LocationDTO { Address = "Ilica 1", Description = "cafe" });

            await locationRepo.Received(1).InsertAsync(Arg.Is<Location>(l =>
                l.Address == "Ilica 1" && l.Description == "cafe"));
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteLocation_NotFound_Throws()
        {
            locationRepo.GetLocationByIdAsync(3).Returns(Task.FromResult<Location?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(() => locationService.DeleteLocation(3));

            Assert.Contains("3", ex.Message);
            await locationRepo.DidNotReceiveWithAnyArgs().DeleteAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task DeleteLocation_Found_DeletesAndSaves()
        {
            var location = new Location { Id = 3 };
            locationRepo.GetLocationByIdAsync(3).Returns(location);

            await locationService.DeleteLocation(3);

            await locationRepo.Received(1).DeleteAsync(location);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task GetAllLocations_ReturnsMappedCollection()
        {
            ICollection<Location> entities = new List<Location> { new(), new() };
            var expected = new List<LocationDTO> { new(), new() };
            locationRepo.GetAllLocationsAsync().Returns(entities);
            mapper.Map<ICollection<LocationDTO>>(entities).Returns(expected);

            Assert.Same(expected, await locationService.GetAllLocations());
        }
        [Fact]
        public async Task GetLocationById_ReturnsMappedDto()
        {
            var entity = new Location { Id = 3 };
            var expected = new LocationDTO();
            locationRepo.GetLocationByIdAsync(3).Returns(entity);
            mapper.Map<LocationDTO>(entity).Returns(expected);

            Assert.Same(expected, await locationService.GetLocationById(3));
        }

        [Fact]
        public async Task GetLocationByName_ReturnsMappedDto()
        {
            var entity = new Location { Address = "Ilica 1" };
            var expected = new LocationDTO();
            locationRepo.GetLocationByNameAsync("Ilica 1").Returns(entity);
            mapper.Map<LocationDTO>(entity).Returns(expected);

            Assert.Same(expected, await locationService.GetLocationByName("Ilica 1"));
        }
        [Fact]
        public async Task UpdateLocation_NotFound_Throws()
        {
            locationRepo.GetLocationByIdAsync(3).Returns(Task.FromResult<Location?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(
                () => locationService.UpdateLocation(3, new LocationDTO()));

            Assert.Contains("3", ex.Message);
            await locationRepo.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateLocation_Found_CopiesFieldsUpdatesAndSaves()
        {
            var found = new Location { Id = 3, Address = "old", Description = "old" };
            locationRepo.GetLocationByIdAsync(3).Returns(found);

            await locationService.UpdateLocation(3, new LocationDTO { Address = "new addr", Description = "new desc" });

            Assert.Equal("new addr", found.Address);
            Assert.Equal("new desc", found.Description);
            await locationRepo.Received(1).UpdateAsync(found);
            await uow.Received(1).SaveChangesAsync();
        }

    }
}
