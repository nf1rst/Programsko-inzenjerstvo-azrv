using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Azrv.TESTS.Integration
{
    public class AdvertisementFlowTests:IntegrationTestBase
    {
        private static ManipulateAdDTO Dto(string userId, int skillId, int locationId) => new()
        {
            UserId = userId,
            SkillId = skillId,
            LocationId = locationId,
            Mode = ExhangeMode.OnSite,
            Description = "I teach guitar"
        };
        [Fact]
        public async Task Create_Offered_IsPersistedAndListedAsActive()
        {
            var (skillId, locationId) = await SeedWorldAsync();

            var created = await RunAsync(sp =>
                sp.GetRequiredService<IAdvertisementService>().CreateAdAsync(Dto("owner", skillId, locationId)));

            var active = await RunAsync(sp =>
                sp.GetRequiredService<IAdvertisementService>().GetActiveAdsAsync());

            Assert.NotNull(created);
            Assert.Single(active);
            await rule.Received(1).CheckAsync("owner", Arg.Any<ManipulateAdDTO>());
        }
        [Fact]
        public async Task Create_SkillNotOffered_ThrowsAndStoresNothing()
        {
            var (skillId, locationId) = await SeedWorldAsync();

            await Assert.ThrowsAsync<NoSuchInstanceException>(() => RunAsync(sp =>
                sp.GetRequiredService<IAdvertisementService>().CreateAdAsync(Dto("requester", skillId, locationId))));

            Assert.Equal(0, await QueryAsync(ctx => ctx.Advertisement.CountAsync()));
        }
        [Fact]
        public async Task Delete_RemovesAdFromDatabase()
        {
            var (skillId, locationId) = await SeedWorldAsync();
            var created = await RunAsync(sp =>
                sp.GetRequiredService<IAdvertisementService>().CreateAdAsync(Dto("owner", skillId, locationId)));

            await RunAsync(async sp =>
            {
                await sp.GetRequiredService<IAdvertisementService>().DeleteAdAsync(created.Id);
                return 0;
            });

            Assert.Equal(0, await QueryAsync(ctx => ctx.Advertisement.CountAsync()));
        }
    }
}
