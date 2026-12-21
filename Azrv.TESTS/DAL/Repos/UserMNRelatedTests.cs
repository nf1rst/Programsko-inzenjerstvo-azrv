using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class UserSkillRepoTests
    {
        private static UserSkill Us(string userId, int skillId, int status) => new()
        {
            UserID = userId,
            SkillID = skillId,
            WantedStatusId = status,
            SkillLevelID = 1
        };

        private static async Task<AzrvContext> SeededAsync(params UserSkill[] userSkills)
        {
            var context = Db.Create();

            foreach (var id in userSkills.Select(us => us.UserID).Distinct())
            {
                context.Users.Add(new User { Id = id, UserName = id });
            }
            await context.AddRangeAsync(userSkills);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
            return context;
        }

        [Fact]
        public async Task AddUserSkillAsync_NeedsSaveToPersist()
        {
            using var ctx = Db.Create();
            var repo = new UserSkillRepo(ctx);

            await repo.AddUserSkillAsync(Us("u1", 1, 1));
            Assert.Empty(ctx.UserSkills);
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.UserSkills);
        }

        [Fact]
        public async Task AddAsync_SavesImmediately()
        {
            using var ctx = Db.Create();

            await new UserSkillRepo(ctx).AddAsync(Us("u1", 1, 1));
            ctx.ChangeTracker.Clear();

            Assert.Single(ctx.UserSkills);
        }

        [Fact]
        public async Task GetUserSkillsByUserIdAsync_ReturnsOnlyThatUsersSkills()
        {
            using var ctx = await SeededAsync(Us("u1", 1, 1), Us("u1", 2, 2), Us("u2", 1, 1));

            var result = await new UserSkillRepo(ctx).GetUserSkillsByUserIdAsync("u1");

            Assert.Equal(2, result.Count);
            Assert.All(result, us => Assert.Equal("u1", us.UserID));
        }

        [Fact]
        public async Task ExistsAsync_MatchesUserSkillAndStatus()
        {
            using var ctx = await SeededAsync(Us("u1", 1, 1));
            var repo = new UserSkillRepo(ctx);

            Assert.True(await repo.ExistsAsync("u1", 1, 1));
            Assert.False(await repo.ExistsAsync("u1", 1, 2));// same skill, other status
            Assert.False(await repo.ExistsAsync("u2", 1, 1));
        }

        [Fact]
        public async Task GetOfferedAsync_OnlyReturnsStatus2()
        {
            using var ctx = await SeededAsync(Us("u1", 1, 2), Us("u1", 2, 1));
            var repo = new UserSkillRepo(ctx);

            Assert.NotNull(await repo.GetOfferedAsync("u1", 1));
            Assert.Null(await repo.GetOfferedAsync("u1", 2));
            Assert.Null(await repo.GetOfferedAsync("u2", 1));
        }

        [Fact]
        public async Task GetByIdForUserAsync_ChecksOwnership()
        {
            var us = Us("u1", 1, 1);
            using var ctx = await SeededAsync(us);
            var repo = new UserSkillRepo(ctx);

            Assert.NotNull(await repo.GetByIdForUserAsync(us.Id, "u1"));
            Assert.Null(await repo.GetByIdForUserAsync(us.Id, "u2"));
        }

        [Fact]
        public async Task GetUserSkillByUserIdAndSkillId_And_GetAllAsync()
        {
            using var ctx = await SeededAsync(Us("u1", 1, 1), Us("u2", 2, 1));
            var repo = new UserSkillRepo(ctx);

            Assert.NotNull(await repo.GetUserSkillByUserIdAndSkillId("u1", 1));
            Assert.Null(await repo.GetUserSkillByUserIdAndSkillId("u1", 2));
            Assert.Equal(2, (await repo.GetAllAsync()).Count);
        }

        [Fact]
        public async Task UpdateUserSkillAsync_PersistsAfterSave()
        {
            var us = Us("u1", 1, 1);
            using var ctx = await SeededAsync(us);
            var repo = new UserSkillRepo(ctx);

            var found = (await repo.GetByIdForUserAsync(us.Id, "u1"))!;
            found.SkillLevelID = 3;
            await repo.UpdateUserSkillAsync(found);
            await ctx.SaveChangesAsync();
            ctx.ChangeTracker.Clear();

            Assert.Equal(3, (await repo.GetByIdForUserAsync(us.Id, "u1"))!.SkillLevelID);
        }

        [Fact]
        public async Task RemoveUserSkillAsync_RemovesAfterSave()
        {
            var us = Us("u1", 1, 1);
            using var ctx = await SeededAsync(us);
            var repo = new UserSkillRepo(ctx);

            await repo.RemoveUserSkillAsync((await repo.GetByIdForUserAsync(us.Id, "u1"))!);
            await ctx.SaveChangesAsync();

            Assert.Empty(ctx.UserSkills);
        }

        [Fact]
        public async Task DeleteAsync_OwnerDeletesAndSavesImmediately()
        {
            var us = Us("u1", 1, 1);
            using var ctx = await SeededAsync(us);

            Assert.True(await new UserSkillRepo(ctx).DeleteAsync(us.Id, "u1"));
            ctx.ChangeTracker.Clear();

            Assert.Empty(ctx.UserSkills);
        }

        [Fact]
        public async Task DeleteAsync_WrongUserOrMissing_ReturnsFalseAndKeepsRow()
        {
            var us = Us("u1", 1, 1);
            using var ctx = await SeededAsync(us);
            var repo = new UserSkillRepo(ctx);

            Assert.False(await repo.DeleteAsync(us.Id, "u2"));
            Assert.False(await repo.DeleteAsync(999, "u1"));
            Assert.Single(ctx.UserSkills);
        }
    }
    public class UserUserRepoTests
    {
        [Fact]
        public async Task GetUserUserByUserIdsAsync_MatchesUserOnEitherSide()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                new UserUser { FirstUserID = "A", SecondUserID = "B" },
                new UserUser { FirstUserID = "C", SecondUserID = "A" },
                new UserUser { FirstUserID = "X", SecondUserID = "Y" });

            var result = await new UserUserRepo(ctx).GetUserUserByUserIdsAsync("A");

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetFriendIdsAsyncAsync_ReturnsSecondUserIds()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                new UserUser { FirstUserID = "A", SecondUserID = "B" },
                new UserUser { FirstUserID = "A", SecondUserID = "C" });

            var result = await new UserUserRepo(ctx).GetFriendIdsAsyncAsync("A");

            Assert.Equal(new[] { "B", "C" }, result.OrderBy(x => x));
        }

        [Fact]
        public async Task GetFriendIdsAsyncAsync_ReturnsFriendsFromBothDirections()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                new UserUser { FirstUserID = "A", SecondUserID = "B" },   // A added B
                new UserUser { FirstUserID = "C", SecondUserID = "A" },   // C added A
                new UserUser { FirstUserID = "X", SecondUserID = "Y" });  // unrelated

            var result = await new UserUserRepo(ctx).GetFriendIdsAsyncAsync("A");

            Assert.Equal(new[] { "B", "C" }, result.OrderBy(x => x));
        }

        [Fact]
        public async Task GetFriendIdsAsyncAsync_NeverReturnsTheUsersOwnId()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new UserUser { FirstUserID = "C", SecondUserID = "A" });

            var result = await new UserUserRepo(ctx).GetFriendIdsAsyncAsync("A");

            Assert.DoesNotContain("A", result);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetFriendIdsAsyncAsync_NoFriends_ReturnsEmpty()
        {
            using var ctx = Db.Create();

            Assert.Empty(await new UserUserRepo(ctx).GetFriendIdsAsyncAsync("A"));
        }
    }
}