using NSubstitute;
using NSubstitute.ExceptionExtensions;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class UserServiceTest
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IUserRepo userRepo = Substitute.For<IUserRepo>();
        private readonly UserService userService;
        public UserServiceTest()
        {
            uow.Users.Returns(userRepo);
            userService = new UserService(uow);
        }
        [Fact]
        public async Task GetUserByUsername_UserExists_MapsUsernameAndBio()
        {
            userRepo.GetUserByUsernameAsync("marko")
                .Returns(new User { UserName = "marko", Bio = "hello" });

            var result = await userService.GetUserByUsername("marko");

            Assert.Equal("marko", result.Username);
            Assert.Equal("hello", result.Bio);
        }
        [Fact]
        public async Task GetUserByUsername_UserNotFound_ThrowsNullReferenceException()
        {
            userRepo.GetUserByUsernameAsync("ghost").Throws<NoSuchInstanceException>();

            await Assert.ThrowsAsync<NoSuchInstanceException>(() => userService.GetUserByUsername("ghost"));
        }
        [Fact]
        public async Task DeleteUser_UserExists_DeletesFoundUser()
        {
            var user = new User { UserName = "marko" };
            userRepo.GetUserByUsernameAsync("marko").Returns(user);

            await userService.DeleteUser("marko");

            await userRepo.Received(1).DeleteUserAsync(user);
        }
        [Fact]
        public async Task InserUser_InsertsUserWithUsernameAndBio()
        {
            await userService.InserUser("marko", "secret", "my bio");

            await userRepo.Received(1).InsertUserAsync(Arg.Is<User>(u =>
                u.UserName == "marko" && u.Bio == "my bio"));
        }
        [Fact]
        public async Task InserUser_PasswordIsNotStoredOnUserEntity()
        {
            User? inserted = null;
            await userRepo.InsertUserAsync(Arg.Do<User>(u => inserted = u));

            await userService.InserUser("marko", "secret", "bio");

            Assert.NotNull(inserted);
            Assert.DoesNotContain("secret", new[] { inserted!.UserName, inserted.Bio });
        }
        [Fact]
        public async Task UpdateUser_UserExists_UpdatesBioAndCallsRepo()
        {
            var user = new User { Id = "u1", Bio = "old" };
            userRepo.GetUserByUserIdAsync("u1").Returns(user);

            await userService.UpdateUser("u1", "new bio");

            Assert.Equal("new bio", user.Bio);
            await userRepo.Received(1).UpdateUserAsync(user);
        }

        [Fact]
        public async Task UpdateUser_UserNotFound_ThrowsNullReferenceException()
        {
            userRepo.GetUserByUserIdAsync("ghost").Throws<NoSuchInstanceException>();

            await Assert.ThrowsAsync<NoSuchInstanceException>(() => userService.UpdateUser("ghost", "bio"));

            await userRepo.DidNotReceiveWithAnyArgs().UpdateUserAsync(default!);
        }
    }
}
