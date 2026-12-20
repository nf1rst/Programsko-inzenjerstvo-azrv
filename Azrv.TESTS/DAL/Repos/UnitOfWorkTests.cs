using NSubstitute;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class UnitOfWorkTests
    {
        private static UnitOfWork Create(AzrvContext context, IUserRepo? users = null, IAdvertisementRepo? ads = null) => new(
                context,
                users ?? Substitute.For<IUserRepo>(),
                Substitute.For<ISkillRepo>(),
                Substitute.For<IUserSkillRepo>(),
                Substitute.For<IUserUserRepo>(),
                ads ?? Substitute.For<IAdvertisementRepo>(),
                Substitute.For<ISkillCategoryRepo>(),
                Substitute.For<ILocationRepo>(),
                Substitute.For<IMeetingRepo>(),
                Substitute.For<IMeetingRequestRepo>(),
                Substitute.For<IMeetingReviewRepo>());

        [Fact]
        public void Properties_ExposeTheInjectedRepos()
        {
            using var ctx = Db.Create();
            var users = Substitute.For<IUserRepo>();
            var ads = Substitute.For<IAdvertisementRepo>();

            var uow = Create(ctx, users, ads);

            Assert.Same(users, uow.Users);
            Assert.Same(ads, uow.Advertisements);
            Assert.NotNull(uow.Skills);
            Assert.NotNull(uow.UserSkills);
            Assert.NotNull(uow.UserUser);
            Assert.NotNull(uow.SkillCategories);
            Assert.NotNull(uow.Locations);
            Assert.NotNull(uow.Meetings);
            Assert.NotNull(uow.MeetingRequests);
            Assert.NotNull(uow.MeetingReviews);
        }

        [Fact]
        public async Task SaveChangesAsync_PersistsPendingChangesAndReturnsCount()
        {
            using var ctx = Db.Create();
            var uow = Create(ctx);
            ctx.Location.Add(new Location { Address = "a" });

            var count = await uow.SaveChangesAsync();

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task SaveChangesAsync_NothingPending_ReturnsZero()
        {
            using var ctx = Db.Create();

            Assert.Equal(0, await Create(ctx).SaveChangesAsync());
        }

        [Fact]
        public void Dispose_DisposesTheContext()
        {
            var ctx = Db.Create();
            Create(ctx).Dispose();

            Assert.Throws<ObjectDisposedException>(() => ctx.Location.ToList());
        }
    }
}
