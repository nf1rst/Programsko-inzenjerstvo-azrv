using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Skills;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class SkillServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly ISkillRepo skillRepo = Substitute.For<ISkillRepo>();
        private readonly SkillService skillService;

        public SkillServiceTests()
        {
            uow.Skills.Returns(skillRepo);
            skillService = new SkillService(uow, mapper);
        }
        [Fact]
        public async Task CreateSkillAsync_CategoryDoesNotExist_ReturnsInvalidCategory()
        {
            skillRepo.CategoryExistsAsync(9).Returns(false);

            var result = await skillService.CreateSkillAsync(new ManipulateSkillDTO { Name = "Guitar", SkillCategoryId = 9 });

            Assert.Equal(CreateSkillResult.InvalidCategory, result);
            await skillRepo.DidNotReceiveWithAnyArgs().NameExists(default!);
            await skillRepo.DidNotReceiveWithAnyArgs().InsertSkillAsync(default!);
        }

        [Fact]
        public async Task CreateSkillAsync_NameExists_ReturnsDuplicate_AndChecksTrimmedName()
        {
            skillRepo.CategoryExistsAsync(1).Returns(true);
            skillRepo.NameExists("Guitar").Returns(true);

            var result = await skillService.CreateSkillAsync(new ManipulateSkillDTO { Name = "  Guitar  ", SkillCategoryId = 1 });

            Assert.Equal(CreateSkillResult.Duplicate, result);
            await skillRepo.Received(1).NameExists("Guitar");
            await skillRepo.DidNotReceiveWithAnyArgs().InsertSkillAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task CreateSkillAsync_Valid_InsertsTrimmedSkillAndSaves()
        {
            skillRepo.CategoryExistsAsync(2).Returns(true);
            skillRepo.NameExists("Guitar").Returns(false);

            var result = await skillService.CreateSkillAsync(new ManipulateSkillDTO { Name = "  Guitar ", SkillCategoryId = 2 });

            Assert.Equal(CreateSkillResult.Created, result);
            await skillRepo.Received(1).InsertSkillAsync(Arg.Is<Skill>(s =>
                s.Name == "Guitar" && s.SkillCategoryID == 2));
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteSkillByIdAsync_NotFound_ReturnsFalse()
        {
            skillRepo.GetByIdAsync(1).Returns(Task.FromResult<Skill?>(null));

            Assert.False(await skillService.DeleteSkillByIdAsync(1));

            await skillRepo.DidNotReceiveWithAnyArgs().DeleteSkillAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task DeleteSkillByIdAsync_Found_DeletesSavesAndReturnsTrue()
        {
            var skill = new Skill { Id = 1 };
            skillRepo.GetByIdAsync(1).Returns(skill);

            Assert.True(await skillService.DeleteSkillByIdAsync(1));

            await skillRepo.Received(1).DeleteSkillAsync(skill);
            await uow.Received(1).SaveChangesAsync();
        }
       
    }
}
