using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class UserSkillServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly ISkillRepo skillRepo = Substitute.For<ISkillRepo>();
        private readonly IUserSkillRepo userSkillRepo = Substitute.For<IUserSkillRepo>();
        private readonly UserSkillService userSkillService;
        public UserSkillServiceTests()
        {
            uow.Skills.Returns(skillRepo);
            uow.UserSkills.Returns(userSkillRepo);
            userSkillService = new UserSkillService(uow, mapper);
        }
        [Fact]
        public async Task GetMineAsync_MapsUserSkillsWithSkillNames()
        {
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

            var result = await userSkillService.GetMineAsync("u1");

            Assert.Equal(2, result.Count);
            Assert.Equal(10, result[0].Id);
            Assert.Equal(1, result[0].SkillId);
            Assert.Equal("Guitar", result[0].SkillName);
            Assert.Equal(1, result[0].Status);
            Assert.Equal(3, result[0].Level);
            Assert.Equal("Chess", result[1].SkillName);
        }
        [Fact]
        public async Task GetMineAsync_UnknownSkillId_UsesEmptyName()
        {
            skillRepo.GetAllAsync().Returns(new List<Skill> { new() { Id = 1, Name = "Guitar" } });
            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>
            {
                new() { Id = 10, SkillID = 999, WantedStatusId = 1, SkillLevelID = 1 }
            });

            var result = await userSkillService.GetMineAsync("u1");

            Assert.Equal("", result.Single().SkillName);
        }

        [Fact]
        public async Task GetMineAsync_NoUserSkills_ReturnsEmptyList()
        {
            skillRepo.GetAllAsync().Returns(new List<Skill>());
            userSkillRepo.GetUserSkillsByUserIdAsync("u1").Returns(new List<UserSkill>());

            Assert.Empty(await userSkillService.GetMineAsync("u1"));
        }
        [Theory]
        [InlineData(0, 1)]
        [InlineData(3, 1)]
        [InlineData(1, 0)]
        [InlineData(1, 4)]
        public async Task AddAsync_InvalidStatusOrLevel_ReturnsInvalid(int status, int level)
        {
            skillRepo.ExistsAsync(Arg.Any<int>()).Returns(true);
            var dto = new AddUserSkillDTO { SkillId = 5, Status = status, Level = level };

            var result = await userSkillService.AddAsync("u1", dto);

            Assert.Equal(UserSkillResult.Invalid, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().AddUserSkillAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task AddAsync_SkillDoesNotExist_ReturnsInvalid()
        {
            skillRepo.ExistsAsync(5).Returns(false);

            var result = await userSkillService.AddAsync("u1", new AddUserSkillDTO { SkillId = 5, Status = 1, Level = 2 });

            Assert.Equal(UserSkillResult.Invalid, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().ExistsAsync(default!, default, default);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task AddAsync_AlreadyExists_ReturnsDuplicate()
        {
            skillRepo.ExistsAsync(5).Returns(true);
            userSkillRepo.ExistsAsync("u1", 5, 1).Returns(true);

            var result = await userSkillService.AddAsync("u1", new AddUserSkillDTO { SkillId = 5, Status = 1, Level = 2 });

            Assert.Equal(UserSkillResult.Duplicate, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().AddUserSkillAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 3)]
        public async Task AddAsync_Valid_AddsSavesAndReturnsSuccess(int status, int level)
        {
            skillRepo.ExistsAsync(5).Returns(true);
            userSkillRepo.ExistsAsync("u1", 5, status).Returns(false);

            var result = await userSkillService.AddAsync("u1", new AddUserSkillDTO { SkillId = 5, Status = status, Level = level });

            Assert.Equal(UserSkillResult.Success, result);
            await userSkillRepo.Received(1).AddUserSkillAsync(Arg.Is<UserSkill>(us =>
                us.UserID == "u1" &&
                us.SkillID == 5 &&
                us.WantedStatusId == status &&
                us.SkillLevelID == level));
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task RemoveAsync_NotFound_ReturnsNotFound()
        {
            userSkillRepo.GetByIdForUserAsync(10, "u1").Returns(Task.FromResult<UserSkill?>(null));

            var result = await userSkillService.RemoveAsync("u1", 10);

            Assert.Equal(UserSkillResult.NotFound, result);
            await userSkillRepo.DidNotReceiveWithAnyArgs().RemoveUserSkillAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task RemoveAsync_Found_RemovesSavesAndReturnsSuccess()
        {
            var userSkill = new UserSkill { Id = 10, UserID = "u1" };
            userSkillRepo.GetByIdForUserAsync(10, "u1").Returns(userSkill);

            var result = await userSkillService.RemoveAsync("u1", 10);

            Assert.Equal(UserSkillResult.Success, result);
            await userSkillRepo.Received(1).RemoveUserSkillAsync(userSkill);
            await uow.Received(1).SaveChangesAsync();
        }
    }
}
