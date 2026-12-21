using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
        internal sealed class MeetingSeed
        {
            private readonly Dictionary<string, User> _users = new();

            private User GetOrCreateUser(string id, string prefix)
            {
                if (!_users.TryGetValue(id, out var user))
                {
                    user = new User { Id = id, UserName = $"{prefix}-{id}" };
                    _users[id] = user;
                }
                return user;
            }

            public MeetingRequest Request(
                string ownerId,
                string requesterId,
                DateTime created,
                MeetingRequestStaus status = MeetingRequestStaus.Pending) => new()
                {
                    CreatedAt = created,
                    MeetingRequestStatus = status,
                    Requester = GetOrCreateUser(requesterId, "req"),
                    Advertisement = new Advertisement
                    {
                        UserSkill = new UserSkill
                        {
                            UserID = ownerId,
                            User = GetOrCreateUser(ownerId, "own"),
                            Skill = new Skill
                            {
                                Name = "skill-" + ownerId + requesterId,
                                SkillCategory = new SkillCategory { Name = "c" + ownerId + requesterId }
                            }
                        }
                    }
                };
        }
        public class MeetingRepoTests
        {
            private readonly MeetingSeed meetingSeed = new MeetingSeed();
            [Fact]
            public async Task InsertAsync_PersistsAfterSave()
            {
                using var ctx = Db.Create();

                await new MeetingRepo(ctx).InsertAsync(new Meeting { MeetingRequest = meetingSeed.Request("o", "r", DateTime.UtcNow) });
                await ctx.SaveChangesAsync();

                Assert.Single(ctx.Meetings);
            }
            [Fact]
            public async Task GetByIdWithDetailsAsync_IncludesRequestAdAndUserSkill()
            {
                using var ctx = Db.Create();
                var m = new Meeting { MeetingRequest = meetingSeed.Request("o", "r", DateTime.UtcNow) };
                await ctx.SeedAsync(m);
                var repo = new MeetingRepo(ctx);

                var found = await repo.GetByIdWithDetailsAsync(m.Id);

                Assert.Equal("o", found!.MeetingRequest.Advertisement.UserSkill.UserID);
                Assert.Null(await repo.GetByIdWithDetailsAsync(999));
            }
            [Fact]
            public async Task GetForUserAsync_ReturnsMeetingsWhereUserIsRequesterOrOwner_NewestFirst()
            {
                using var ctx = Db.Create();
                await ctx.SeedAsync(
                    new Meeting { CreatedAt = new DateTime(2026, 1, 1), MeetingRequest = meetingSeed.Request("me", "x", DateTime.UtcNow) }, //owned
                    new Meeting { CreatedAt = new DateTime(2026, 2, 1), MeetingRequest = meetingSeed.Request("y", "me", DateTime.UtcNow) },//requests
                    new Meeting { CreatedAt = new DateTime(2026, 3, 1), MeetingRequest = meetingSeed.Request("a", "b", DateTime.UtcNow) });// unrelated

                var result = (await new MeetingRepo(ctx).GetForUserAsync("me")).ToList();

                Assert.Equal(2, result.Count);
                Assert.True(result[0].CreatedAt > result[1].CreatedAt);
                Assert.NotNull(result[0].MeetingRequest.Requester);
                Assert.NotNull(result[0].MeetingRequest.Advertisement.UserSkill.Skill);
            }
        }
        public class MeetingRequestRepoTests
        {
        private readonly MeetingSeed meetingSeed = new MeetingSeed();
        [Fact]
        public async Task InsertAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();

            await new MeetingRequestRepo(ctx).InsertAsync(meetingSeed.Request("o", "r", DateTime.UtcNow));
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.MeetingRequests);
        }

        [Fact]
        public async Task GetByIdAsync_IncludesDetails_AndMissingReturnsNull()
        {
            using var ctx = Db.Create();
            var r = meetingSeed.Request("o", "r", DateTime.UtcNow);
            await ctx.SeedAsync(r);
            var repo = new MeetingRequestRepo(ctx);

            var found = await repo.GetByIdAsync(r.Id);

            Assert.NotNull(found!.Requester);
            Assert.Equal("o", found.Advertisement.UserSkill.UserID);
            Assert.Null(await repo.GetByIdAsync(999));
        }

        [Fact]
        public async Task GetReceivedAsync_ReturnsOnlyRequestsToOwnersAds_NewestFirst()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                meetingSeed.Request("me", "a", new DateTime(2026, 1, 1)),
                meetingSeed.Request("me", "b", new DateTime(2026, 2, 1)),
                meetingSeed.Request("other", "me", new DateTime(2026, 3, 1)));

            var result = (await new MeetingRequestRepo(ctx).GetReceivedAsync("me")).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("b", result[0].RequesterID);
        }

        [Fact]
        public async Task GetSentAsync_ReturnsOnlyRequestsByRequester_NewestFirst()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(
                meetingSeed.Request("a", "me", new DateTime(2026, 1, 1)),
                meetingSeed.Request("b", "me", new DateTime(2026, 2, 1)),
                meetingSeed.Request("me", "other", new DateTime(2026, 3, 1)));

            var result = (await new MeetingRequestRepo(ctx).GetSentAsync("me")).ToList();

            Assert.Equal(2, result.Count);
            Assert.True(result[0].CreatedAt > result[1].CreatedAt);
        }

        [Fact]
        public async Task PedingExistsAsync_OnlyTrueForPendingRequestOfSameUserAndAd()
        {
            using var ctx = Db.Create();
            var pending = meetingSeed.Request("o", "r", DateTime.UtcNow);
            var accepted = meetingSeed.Request("o2", "r", DateTime.UtcNow, MeetingRequestStaus.Accepted);
            await ctx.SeedAsync(pending, accepted);
            var repo = new MeetingRequestRepo(ctx);

            Assert.True(await repo.PedingExistsAsync("r", pending.AdvertisementID));
            Assert.False(await repo.PedingExistsAsync("r", accepted.AdvertisementID)); // not pending
            Assert.False(await repo.PedingExistsAsync("someone-else", pending.AdvertisementID));
        }
    }
}
