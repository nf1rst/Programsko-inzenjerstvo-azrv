using NSubstitute;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Application.Services
{

    public class AdminServiceTest
    {
        private User NewUser()
        {
            return new User()
            {
                UserName = "asdf@asdf.asdf",
                Email = "asdf@adsf.asdf"
            };
        }
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();

        [Fact]
        public async Task GetAllUserProfileAsync_IfNoUsers_RetutnsEmptyList()
        {
            uow.Users.GetAllAsync().Returns(Array.Empty<User>());
            var users = await uow.Users.GetAllAsync();
            Assert.Empty(users);
        }
        [Fact]
        public async Task GetAllUserProfilesAsync_ReturnsListOfUsers()
        {
            uow.Users.GetAllAsync().Returns(new List<User> { NewUser(), NewUser() });
            var users = await uow.Users.GetAllAsync();
            Assert.Equal(2, users.Count);
        }
    }
}
