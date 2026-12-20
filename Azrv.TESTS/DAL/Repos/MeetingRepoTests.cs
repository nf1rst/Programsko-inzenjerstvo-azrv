using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class MeetingRepoTests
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
}
