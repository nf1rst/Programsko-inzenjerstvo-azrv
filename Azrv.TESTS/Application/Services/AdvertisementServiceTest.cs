using AutoMapper;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services.Rules;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;

namespace Azrv.TESTS.Application.Services
{
    public class AdvertisementServiceTest
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly IAdvertisementRepo adRepo = Substitute.For<IAdvertisementRepo>();
        private readonly IUserSkillRepo userSkillRepo = Substitute.For<IUserSkillRepo>();

        public AdvertisementServiceTest()
        {
            uow.Advertisements.Returns(adRepo);
            uow.UserSkills.Returns(userSkillRepo);
        }
        private AdvertisementService CreateSut(params IAdPublishingRule[] rules)
                  => new(uow, mapper, rules);
        private static ManipulateAdDTO ValidDto() => new()
        {
            UserId = "user-1",
            SkillId = 5,
            Description = "I can teach guitar",
            LocationId = 3,
            Mode=ExhangeMode.OnSite
        };
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task CreateAdAsync_MissingUserId_Throws(string? userId)
        {
            var rule = Substitute.For<IAdPublishingRule>();
            var dto = ValidDto();
            dto.UserId = userId!;

            await Assert.ThrowsAsync<ArgumentException>(() => CreateSut(rule).CreateAdAsync(dto));

            await rule.DidNotReceiveWithAnyArgs().CheckAsync(default!, default!);
            await adRepo.DidNotReceiveWithAnyArgs().CreateAsync(default!);
        }
        [Fact]
        public async Task CreateAdAsync_RuleRejects_StopsChainAndDoesNotPersist()
        {
            var dto = ValidDto();
            var failing = Substitute.For<IAdPublishingRule>();
            failing.CheckAsync(dto.UserId, dto).ThrowsAsync(new InvalidOperationException("rule failed"));
            var second = Substitute.For<IAdPublishingRule>();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => CreateSut(failing, second).CreateAdAsync(dto));

            Assert.Equal("rule failed", ex.Message);
            await second.DidNotReceiveWithAnyArgs().CheckAsync(default!, default!);
            await userSkillRepo.DidNotReceiveWithAnyArgs().GetOfferedAsync(default!, default);
            await adRepo.DidNotReceiveWithAnyArgs().CreateAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task CreateAdAsync_AllRulesPass_RunsRulesInOrder()
        {
            var dto = ValidDto();
            var order = new List<int>();

            var r1 = Substitute.For<IAdPublishingRule>();
            r1.When(r => r.CheckAsync(dto.UserId, dto)).Do(_ => order.Add(1));
            var r2 = Substitute.For<IAdPublishingRule>();
            r2.When(r => r.CheckAsync(dto.UserId, dto)).Do(_ => order.Add(2));

            userSkillRepo.GetOfferedAsync(dto.UserId, dto.SkillId).Returns(new UserSkill());
            mapper.Map<AdDTO>(Arg.Any<Advertisement>()).Returns(new AdDTO());

            await CreateSut(r1, r2).CreateAdAsync(dto);

            Assert.Equal(new[] { 1, 2 }, order);
        }

        [Fact]
        public async Task CreateAdAsync_SkillNotOffered_Throws()
        {
            var dto = ValidDto();
            userSkillRepo.GetOfferedAsync(dto.UserId, dto.SkillId)
                         .Returns(Task.FromResult<UserSkill?>(null));

            await Assert.ThrowsAsync<NoSuchInstanceException>(() => CreateSut().CreateAdAsync(dto));

            await adRepo.DidNotReceiveWithAnyArgs().CreateAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task CreateAdAsync_Valid_CreatesSavesAndMapsReloadedAd()
        {
            var dto = ValidDto();
            Advertisement? created = null;
            var reloaded = new Advertisement();
            var expected = new AdDTO();

            userSkillRepo.GetOfferedAsync(dto.UserId, dto.SkillId).Returns(new UserSkill());
            await adRepo.CreateAsync(Arg.Do<Advertisement>(a => created = a));
            adRepo.GetByIdWithDetailsAsync(Arg.Any<int>()).Returns(reloaded);
            mapper.Map<AdDTO>(reloaded).Returns(expected);

            var result = await CreateSut(Substitute.For<IAdPublishingRule>()).CreateAdAsync(dto);

            Assert.Same(expected, result);
            Assert.NotNull(created);
            Assert.Equal(dto.Description, created!.Description); // ADJUST
            await adRepo.Received(1).CreateAsync(Arg.Any<Advertisement>());
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task CreateAdAsync_ReloadReturnsNull_MapsCreatedAd()
        {
            var dto = ValidDto();
            Advertisement? created = null;
            var expected = new AdDTO();

            userSkillRepo.GetOfferedAsync(dto.UserId, dto.SkillId).Returns(new UserSkill());
            await adRepo.CreateAsync(Arg.Do<Advertisement>(a => created = a));
            adRepo.GetByIdWithDetailsAsync(Arg.Any<int>()).Returns(Task.FromResult<Advertisement?>(null));
            mapper.Map<AdDTO>(Arg.Any<Advertisement>()).Returns(expected);

            var result = await CreateSut().CreateAdAsync(dto);

            Assert.Same(expected, result);
            mapper.Received(1).Map<AdDTO>(created!);
        }
        [Fact]
        public async Task DeleteAdAsync_NotFound_Throws()
        {
            adRepo.GetByIdAsync(42).Returns(Task.FromResult<Advertisement?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(() => CreateSut().DeleteAdAsync(42));

            Assert.Contains("42", ex.Message);
            await adRepo.DidNotReceiveWithAnyArgs().DeleteAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteAdAsync_Found_DeletesAndSaves()
        {
            var ad = new Advertisement();
            adRepo.GetByIdAsync(1).Returns(ad);

            await CreateSut().DeleteAdAsync(1);

            await adRepo.Received(1).DeleteAsync(ad);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task GetAdByIdAsync_NotFound_Throws()
        {
            adRepo.GetByIdWithDetailsAsync(7).Returns(Task.FromResult<Advertisement?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(() => CreateSut().GetAdByIdAsync(7));

            Assert.Contains("7", ex.Message);
        }

        [Fact]
        public async Task GetAdByIdAsync_Found_ReturnsMappedDto()
        {
            var ad = new Advertisement();
            var expected = new AdDTO();
            adRepo.GetByIdWithDetailsAsync(7).Returns(ad);
            mapper.Map<AdDTO>(ad).Returns(expected);

            var result = await CreateSut().GetAdByIdAsync(7);

            Assert.Same(expected, result);
        }
        [Fact]
        public async Task GetActiveAdsAsync_PassesFiltersAndMapsResult()
        {
            var ads = new List<Advertisement> { new(), new() };
            var expected = new List<AdDTO> { new(), new() };
            adRepo.GetActiveAsync(3, ExhangeMode.OnSite).Returns(ads);
            mapper.Map<ICollection<AdDTO>>(ads).Returns(expected);

            var result = await CreateSut().GetActiveAdsAsync(3, ExhangeMode.OnSite);

            Assert.Same(expected, result);
            await adRepo.Received(1).GetActiveAsync(3, ExhangeMode.OnSite);
        }

        [Fact]
        public async Task GetActiveAdsAsync_NoFilters_PassesNulls()
        {
            adRepo.GetActiveAsync(null, null).Returns(new List<Advertisement>());
            mapper.Map<ICollection<AdDTO>>(Arg.Any<object>()).Returns(new List<AdDTO>());

            await CreateSut().GetActiveAdsAsync();

            await adRepo.Received(1).GetActiveAsync(null, null);
        }
    }
}
