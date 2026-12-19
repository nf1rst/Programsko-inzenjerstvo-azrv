using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.UserUser;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class UserUserServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly IUserUserRepo userUserRepo = Substitute.For<IUserUserRepo>();
        private readonly UserUserService userUserService;
        public UserUserServiceTests()
        {
            uow.UserUser.Returns(userUserRepo);
            userUserService = new UserUserService(uow, mapper);
        }
        [Fact]
        public async Task GetAllUserUserByUserIds_ReturnsMappedCollection()
        {
            var entities = new List<UserUser> { new(), new() };
            var expected = new List<UserUserDTO> { new(), new() };
            userUserRepo.GetUserUserByUserIdsAsync("u1").Returns(entities);
            mapper.Map<ICollection<UserUserDTO>>(entities).Returns(expected);

            var result = await userUserService.GetAllUserUserByUserIds("u1");

            Assert.Same(expected, result);
        }
        [Fact]
        public async Task GetAllUserUserByUserIds_PassesUserIdToRepo()
        {
            userUserRepo.GetUserUserByUserIdsAsync("u42").Returns(new List<UserUser>());
            mapper.Map<ICollection<UserUserDTO>>(Arg.Any<object>()).Returns(new List<UserUserDTO>());

            await userUserService.GetAllUserUserByUserIds("u42");

            await userUserRepo.Received(1).GetUserUserByUserIdsAsync("u42");
        }

        [Fact]
        public async Task GetAllUserUserByUserIds_NoRelations_ReturnsEmptyCollection()
        {
            var entities = new List<UserUser>();
            userUserRepo.GetUserUserByUserIdsAsync("u1").Returns(entities);
            mapper.Map<ICollection<UserUserDTO>>(entities).Returns(new List<UserUserDTO>());

            var result = await userUserService.GetAllUserUserByUserIds("u1");

            Assert.Empty(result);
        }
    }
}
