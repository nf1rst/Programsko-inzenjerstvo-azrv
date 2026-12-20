using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class MeetingReviewRepoTEsts
    {
        private static MeetingReview Review(string reviewer, string reviewed, int meetingId, DateTime created) => new()
        {
            MeetingId = meetingId,
            ReviewerID = reviewer,
            ReviewedUserID = reviewed,
            Grade = 5,
            CreatedAt = created,
            Reviewer = new User { Id = reviewer, UserName = "name-" + reviewer }
        };
        [Fact]
        public async Task InsertMeetingAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();

            await new MeetingReviewRepo(ctx).InsertMeetingAsync(Review("a", "b", 1, DateTime.UtcNow));
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.MeetingReviews);
        }

        [Fact]
        public async Task DeleteMeetingAsync_RemovesAfterSave()
        {
            using var ctx = Db.Create();
            var r = Review("a", "b", 1, DateTime.UtcNow);
            await ctx.SeedAsync(r);
            var repo = new MeetingReviewRepo(ctx);

            await repo.DeleteMeetingAsync((await repo.GetMeetingByIdAsync(r.Id))!);
            await ctx.SaveChangesAsync();

            Assert.Empty(ctx.MeetingReviews);
        }

        [Fact]
        public async Task ExistsAsync_MatchesMeetingAndReviewer()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(Review("a", "b", 1, DateTime.UtcNow));
            var repo = new MeetingReviewRepo(ctx);

            Assert.True(await repo.ExistsAsync(1, "a"));
            Assert.False(await repo.ExistsAsync(1, "b"));// b was reviewed, did not review
            Assert.False(await repo.ExistsAsync(2, "a"));
        }

        [Fact]
        public async Task GetAboutUserAsync_FiltersByReviewedUser_NewestFirst_WithReviewer()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                Review("a", "me", 1, new DateTime(2026, 1, 1)),
                Review("b", "me", 2, new DateTime(2026, 2, 1)),
                Review("c", "someone", 3, new DateTime(2026, 3, 1)));

            var result = await new MeetingReviewRepo(ctx).GetAboutUserAsync("me");

            Assert.Equal(2, result.Count);
            Assert.Equal("b", result[0].ReviewerID);
            Assert.Equal("name-b", result[0].Reviewer.UserName);
        }

        [Fact]
        public async Task GetAllMeetingsAsync_And_GetMeetingByIdAsync()
        {
            using var ctx = Db.Create();
            var r = Review("a", "b", 1, DateTime.UtcNow);
            await ctx.SeedAsync(r, Review("c", "d", 2, DateTime.UtcNow));
            var repo = new MeetingReviewRepo(ctx);

            Assert.Equal(2, (await repo.GetAllMeetingsAsync()).Count);
            Assert.NotNull(await repo.GetMeetingByIdAsync(r.Id));
            Assert.Null(await repo.GetMeetingByIdAsync(999));
        }
    }
}
