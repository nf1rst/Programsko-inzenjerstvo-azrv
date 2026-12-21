using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class UserRepoTests
    {
        private static User U(string id, string name, string? bio = null) => new() { Id = id, UserName = name, Bio = bio };
        [Fact]
        public async Task InsertUserAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();

            await new UserRepo(ctx).InsertUserAsync(U("1", "marko"));
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.Users);
        }

        [Fact]
        public async Task GetUserByUserIdAsync_And_ByUsername()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "marko"));
            var repo = new UserRepo(ctx);

            Assert.Equal("marko", (await repo.GetUserByUserIdAsync("1")).UserName);
            Assert.Equal("1", (await repo.GetUserByUsernameAsync("marko")).Id);
            Assert.Null(await repo.GetUserByUserIdAsync("x"));
            Assert.Null(await repo.GetUserByUsernameAsync("x"));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsUntrackedUser_OrNull()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "marko"));
            var repo = new UserRepo(ctx);

            var user = await repo.GetByIdAsync("1");

            Assert.NotNull(user);
            Assert.Empty(ctx.ChangeTracker.Entries());
            Assert.Null(await repo.GetByIdAsync("x"));
        }

        [Fact]
        public async Task GetByIdsAsync_ReturnsOnlyRequestedUsers()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "a"), U("2", "b"), U("3", "c"));

            var result = await new UserRepo(ctx).GetByIdsAsync(new List<string> { "1", "3", "nope" });

            Assert.Equal(new[] { "1", "3" }, result.Select(u => u.Id).OrderBy(i => i));
        }

        [Fact]
        public async Task GetByIdsAsync_EmptyList_ReturnsEmpty()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "a"));

            Assert.Empty(await new UserRepo(ctx).GetByIdsAsync(new List<string>()));
        }

        [Fact]
        public async Task UpdateUserAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "a", "old"));
            var repo = new UserRepo(ctx);

            var user = await repo.GetUserByUserIdAsync("1");
            user.Bio = "new";
            await repo.UpdateUserAsync(user);
            await ctx.SaveChangesAsync();
            ctx.ChangeTracker.Clear();

            Assert.Equal("new", (await repo.GetByIdAsync("1"))!.Bio);
        }

        [Fact]
        public async Task DeleteUserAsync_RemovesAfterSave()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "a"));
            var repo = new UserRepo(ctx);

            await repo.DeleteUserAsync(await repo.GetUserByUserIdAsync("1"));
            await ctx.SaveChangesAsync();

            Assert.Empty(ctx.Users);
        }

        [Fact]
        public async Task UpdateBioAsync_SavesImmediatelyWithoutUnitOfWork()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "a", "old"));
            var repo = new UserRepo(ctx);

            Assert.True(await repo.UpdateBioAsync("1", "new"));
            ctx.ChangeTracker.Clear();

            Assert.Equal("new", (await repo.GetByIdAsync("1"))!.Bio);
        }

        [Fact]
        public async Task UpdateBioAsync_UnknownUser_ReturnsFalse()
        {
            using var ctx = Db.Create();

            Assert.False(await new UserRepo(ctx).UpdateBioAsync("x", "bio"));
        }

        [Fact]
        public async Task GetAllAsync_OrdersByUserName()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(U("1", "zed"), U("2", "ana"), U("3", "marko"));

            var result = await new UserRepo(ctx).GetAllAsync();

            Assert.Equal(new[] { "ana", "marko", "zed" }, result.Select(u => u.UserName));
        }
    }
}

