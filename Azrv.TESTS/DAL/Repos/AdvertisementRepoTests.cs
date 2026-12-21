using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class AdvertisementRepoTests
    {
        private static Advertisement NewAd(int skillId, ExhangeMode mode, AdStatus status, DateTime created) => new()
        {
            AdStatus = status,
            Mode = mode,
            CreatedAt = created,
            Location=new Location
            {
                Id=skillId,
                Address="Adress 45"
            },
            UserSkill = new UserSkill
            {
                UserID = "u" + skillId,
                SkillID = skillId,
                User = new User { Id = "u" + skillId, UserName = "user" + skillId },
                Skill = new Skill { Id = skillId, Name = "skill" + skillId, SkillCategory = new SkillCategory { Name = "cat" + skillId } }
            }
        };
        [Fact]
        public async Task CreateAsync_AddsOnlyAfterSave()
        {
            using var ctx = Db.Create();
            var repo = new AdvertisementRepo(ctx, Substitute.For<IMapper>());

            var ad = await repo.CreateAsync(new Advertisement());
            await ctx.SaveChangesAsync();

            Assert.Same(ad, ctx.Advertisement.Single());
        }
        [Fact]
        public async Task DeleteAsync_RemovesAfterSave()
        {
            using var context = Db.Create();
            var ad = new Advertisement();
            await context.SeedAsync(ad);
            var repo = new AdvertisementRepo(context, Substitute.For<IMapper>());

            await repo.DeleteAsync(context.Advertisement.Single());
            await context.SaveChangesAsync();

            Assert.Empty(context.Advertisement);
        }
        [Fact]
        public async Task GetActiveAsync_ReturnsOnlyActive_NewestFirst()
        {
            using var ctx = Db.Create();
            var inactive = Enum.GetValues<AdStatus>().First(s => s != AdStatus.Active);
            var mode = Enum.GetValues<ExhangeMode>()[0];
            await ctx.SeedAsync(
                NewAd(1, mode, AdStatus.Active, new DateTime(2026, 1, 1)),
                NewAd(2, mode, AdStatus.Active, new DateTime(2026, 3, 1)),
                NewAd(3, mode, inactive, new DateTime(2026, 2, 1)));

            var result = await new AdvertisementRepo(ctx, Substitute.For<IMapper>()).GetActiveAsync(null, null);

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].UserSkill.SkillID);
            Assert.NotNull(result[0].UserSkill.User);
        }

        [Fact]
        public async Task GetActiveAsync_FiltersBySkillAndMode()
        {
            using var ctx = Db.Create();
            var modes = Enum.GetValues<ExhangeMode>();
            await ctx.SeedAsync(
                NewAd(1, modes[0], AdStatus.Active, DateTime.UtcNow),
                NewAd(2, modes[0], AdStatus.Active, DateTime.UtcNow),
                NewAd(3, modes[1], AdStatus.Active, DateTime.UtcNow));
            var repo = new AdvertisementRepo(ctx, Substitute.For<IMapper>());

            Assert.Single(await repo.GetActiveAsync(1, null));
            Assert.Single(await repo.GetActiveAsync(null, modes[1]));
            Assert.Empty(await repo.GetActiveAsync(3, modes[0]));
        }
        [Fact]
        public async Task GetByIdWithDetailsAsync_IncludesRelations_AndMissingReturnsNull()
        {
            using var ctx = Db.Create();
            var ad = NewAd(1, default, AdStatus.Active, DateTime.UtcNow);
            await ctx.SeedAsync(ad);
            var repo = new AdvertisementRepo(ctx, Substitute.For<IMapper>());

            var found = await repo.GetByIdWithDetailsAsync(ad.Id);

            Assert.NotNull(found!.UserSkill.Skill.SkillCategory);
            Assert.Null(await repo.GetByIdWithDetailsAsync(999));
        }
        [Fact]
        public async Task GetByIdAsync_MissingReturnsNull()
        {
            using var ctx = Db.Create();

            Assert.Null(await new AdvertisementRepo(ctx, Substitute.For<IMapper>()).GetByIdAsync(1));
        }
        [Fact]
        public async Task IsActiveAsync_ReflectsStatus()
        {
            using var ctx = Db.Create();
            var inactive = Enum.GetValues<AdStatus>().First(s => s != AdStatus.Active);
            var a = new Advertisement { AdStatus = AdStatus.Active };
            var b = new Advertisement { AdStatus = inactive };
            await ctx.SeedAsync(a, b);
            var repo = new AdvertisementRepo(ctx, Substitute.For<IMapper>());

            Assert.True(await repo.IsActiveAsync(a.Id));
            Assert.False(await repo.IsActiveAsync(b.Id));
        }
    }
}
