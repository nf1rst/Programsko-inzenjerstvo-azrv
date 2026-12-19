using NSubstitute;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class ProfileServiceTest
    {
        private readonly IUserRepo userRepo = Substitute.For<IUserRepo>();
        private readonly ISkillRepo skillRepo = Substitute.For<ISkillRepo>();
        private readonly IUserSkillRepo userSkillRepo = Substitute.For<IUserSkillRepo>();
        private readonly IUserUserRepo friendRepo = Substitute.For<IUserUserRepo>();
        private readonly ProfileService profileService;
        public ProfileServiceTest()
        {
            profileService = new ProfileService(userRepo, skillRepo, userSkillRepo, friendRepo);
        }
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetProfileAsync_InvalidUserId_Throws(string? userId)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => profileService.GetProfileAsync(userId!));

            await userRepo.DidNotReceiveWithAnyArgs().GetByIdAsync(default!);
        }
        [Fact]
        public async Task GetProfileAsync_UserNotFound_ReturnsNullAndSkipsOtherRepos()
        {
            userRepo.GetByIdAsync("u1").Returns(Task.FromResult<User?>(null));

            var result = await profileService.GetProfileAsync("u1");

            Assert.Null(result);
            await skillRepo.DidNotReceive().GetAllAsync();
            await userSkillRepo.DidNotReceiveWithAnyArgs().GetUserSkillsByUserIdAsync(default!);
            await friendRepo.DidNotReceiveWithAnyArgs().GetFriendIdsAsyncAsync(default!);
        }

        [Fact]
        public async Task GetProfileAsync_UserFound_MapsAllFields()
        {
            var user = new User { Id = "u1", UserName = "marko", Bio = "hello", Email="asdf@asdf.asdf" };
            userRepo.GetByIdAsync("u1").Returns(user);

            skillRepo.GetAllAsync().Returns(new List<Skill>
            {
                new() { Id = 1, Name = "Guitar" },
                new() { Id = 2, Name = "Chess" }
            });

            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>
            {
                new() { Id = 10, SkillID = 1, WantedStatusId = 1, SkillLevelID = 3 },
                new() { Id = 11, SkillID = 2, WantedStatusId = 2, SkillLevelID = 1 }
            });

            var friendIds = new List<string> { "f1", "f2" };
            friendRepo.GetFriendIdsAsyncAsync("u1").Returns(friendIds);
            userRepo.GetByIdsAsync(friendIds).Returns(new List<User>
            {
                new() { Id = "f1", UserName = "ana" },
                new() { Id = "f2", UserName = "ivan" }
            });

            var result = await profileService.GetProfileAsync("u1");

            Assert.NotNull(result);
            Assert.Equal("marko", result!.UserName);
            Assert.Equal("hello", result.Bio);

            Assert.Equal(2, result.Skills.Count);
            Assert.Equal(10, result.Skills[0].Id);
            Assert.Equal("Guitar", result.Skills[0].Name);
            Assert.Equal(1, result.Skills[0].Status);
            Assert.Equal(3, result.Skills[0].Level);
            Assert.Equal("Chess", result.Skills[1].Name);

            Assert.Equal(2, result.Friends.Count);
            Assert.Equal("f1", result.Friends[0].Id);
            Assert.Equal("ana", result.Friends[0].Name);
        }
        [Fact]
        public async Task GetProfileAsync_NullUserNames_FallBackToEmptyString()
        {
            userRepo.GetByIdAsync("u1").Returns(new User { Id = "u1", UserName = null });
            skillRepo.GetAllAsync().Returns(new List<Skill>());
            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>());
            var ids = new List<string> { "f1" };
            friendRepo.GetFriendIdsAsyncAsync("u1").Returns(ids);
            userRepo.GetByIdsAsync(ids).Returns(new List<User> { new() { Id = "f1", UserName = null } });

            var result = await profileService.GetProfileAsync("u1");

            Assert.Equal("", result!.UserName);
            Assert.Equal("", result.Friends[0].Name);
        }
        [Fact]
        public async Task GetProfileAsync_UnknownSkillId_UsesEmptyName()
        {
            userRepo.GetByIdAsync("u1").Returns(new User { Id = "u1", UserName = "m" });
            skillRepo.GetAllAsync().Returns(new List<Skill> { new() { Id = 1, Name = "Guitar" } });
            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>
            {
                new() { Id = 10, SkillID = 999, WantedStatusId = 1, SkillLevelID = 1 }
            });
            var ids = new List<string>();
            friendRepo.GetFriendIdsAsyncAsync("u1").Returns(ids);
            userRepo.GetByIdsAsync(ids).Returns(new List<User>());

            var result = await profileService.GetProfileAsync("u1");

            Assert.Equal("", result!.Skills.Single().Name);
        }

        [Fact]
        public async Task GetProfileAsync_NoSkillsNoFriends_ReturnsEmptyLists()
        {
            userRepo.GetByIdAsync("u1").Returns(new User { Id = "u1", UserName = "m" });
            skillRepo.GetAllAsync().Returns(new List<Skill>());
            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>());
            var ids = new List<string>();
            friendRepo.GetFriendIdsAsyncAsync("u1").Returns(ids);
            userRepo.GetByIdsAsync(ids).Returns(new List<User>());

            var result = await profileService.GetProfileAsync("u1");

            Assert.Empty(result!.Skills);
            Assert.Empty(result.Friends);
        }
        [Fact]
        public async Task GetCatalogAsync_MapsSkillsToDtos()
        {
            skillRepo.GetAllAsync().Returns(new List<Skill>
            {
                new() { Id = 1, Name = "Guitar" },
                new() { Id = 2, Name = "Chess" }
            });

            var result = await profileService.GetCatalogAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal("Guitar", result[0].Name);
            Assert.Equal("Chess", result[1].Name);
        }
        [Fact]
        public async Task GetCatalogAsync_NoSkills_ReturnsEmptyList()
        {
            skillRepo.GetAllAsync().Returns(new List<Skill>());

            Assert.Empty(await profileService.GetCatalogAsync());
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task UpdateBioAsync_DelegatesToRepoAndReturnsItsResult(bool repoResult)
        {
            userRepo.UpdateBioAsync("u1", "new bio").Returns(repoResult);

            var result = await profileService.UpdateBioAsync("u1", "new bio");

            Assert.Equal(repoResult, result);
            await userRepo.Received(1).UpdateBioAsync("u1", "new bio");
        }

        [Fact]
        public async Task UpdateBioAsync_NullBio_IsForwarded()
        {
            userRepo.UpdateBioAsync("u1", null).Returns(true);

            Assert.True(await profileService.UpdateBioAsync("u1", null));
        }
        [Theory]
        [InlineData(0, 1)]// status too low
        [InlineData(3, 1)]// status too high
        [InlineData(-1, 2)]
        [InlineData(1, 0)] // level too low
        [InlineData(1, 4)]// level too high
        public async Task AddSkillAsync_InvalidStatusOrLevel_ReturnsInvalid(int status, int level)
        {
            skillRepo.ExistsAsync(Arg.Any<int>()).Returns(true);

            var result = await profileService.AddSkillAsync("u1", 5, status, level);

            Assert.Equal(AddSkillResult.Invalid, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().AddAsync(default!);
        }
        [Fact]
        public async Task AddSkillAsync_SkillDoesNotExist_ReturnsInvalid()
        {
            skillRepo.ExistsAsync(5).Returns(false);

            var result = await profileService.AddSkillAsync("u1", 5, 1, 2);

            Assert.Equal(AddSkillResult.Invalid, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().ExistsAsync(default!, default, default);
            await userSkillRepo.DidNotReceiveWithAnyArgs().AddAsync(default!);
        }
        [Fact]
        public async Task AddSkillAsync_AlreadyExists_ReturnsDuplicate()
        {
            skillRepo.ExistsAsync(5).Returns(true);
            userSkillRepo.ExistsAsync("u1", 5, 1).Returns(true);

            var result = await profileService.AddSkillAsync("u1", 5, 1, 2);

            Assert.Equal(AddSkillResult.Duplicate, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().AddAsync(default!);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 3)]
        public async Task AddSkillAsync_Valid_AddsUserSkillAndReturnsAdded(int status, int level)
        {
            skillRepo.ExistsAsync(5).Returns(true);
            userSkillRepo.ExistsAsync("u1", 5, status).Returns(false);

            var result = await profileService.AddSkillAsync("u1", 5, status, level);

            Assert.Equal(AddSkillResult.Added, result);
            await userSkillRepo.Received(1).AddAsync(Arg.Is<UserSkill>(us =>
                us.UserID == "u1" &&
                us.SkillID == 5 &&
                us.WantedStatusId == status &&
                us.SkillLevelID == level));
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task RemoveSkillAsync_DelegatesWithCorrectArgumentOrder(bool repoResult)
        {
            userSkillRepo.DeleteAsync(10, "u1").Returns(repoResult);

            var result = await profileService.RemoveSkillAsync("u1", 10);

            Assert.Equal(repoResult, result);
            await userSkillRepo.Received(1).DeleteAsync(10, "u1");
        }
    }
}
