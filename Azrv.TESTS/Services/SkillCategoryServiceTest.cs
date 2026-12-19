using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.SkillCategory;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class SkillCategoryServiceTest
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly ISkillCategoryRepo categoryRepo = Substitute.For<ISkillCategoryRepo>(); // ADJUST
        private readonly SkillCategoryService skillCategoryService;
        public SkillCategoryServiceTest()
        {
            uow.SkillCategories.Returns(categoryRepo);
            skillCategoryService = new SkillCategoryService(uow, mapper);
        }
        [Fact]
        public async Task CreateAsync_NameExists_ReturnsDuplicate()
        {
            categoryRepo.NameExistsAsync("Music").Returns(true);

            var result = await skillCategoryService.CreateAsync(new ManipulateSkillCategoryDTO { Name = " Music " });

            Assert.Equal(CategoryResult.Duplicate, result);
            await categoryRepo.DidNotReceiveWithAnyArgs().InsertAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task CreateAsync_Valid_InsertsTrimmedNameAndSaves()
        {
            categoryRepo.NameExistsAsync("Music").Returns(false);

            var result = await skillCategoryService.CreateAsync(new ManipulateSkillCategoryDTO { Name = "  Music " });

            Assert.Equal(CategoryResult.Success, result);
            await categoryRepo.Received(1).InsertAsync(Arg.Is<SkillCategory>(c => c.Name == "Music"));
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteAsync_NotFound_Throws()
        {
            categoryRepo.GetByIdAsync(4).Returns(Task.FromResult<SkillCategory?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(() => skillCategoryService.DeleteAsync(4));

            Assert.Contains("4", ex.Message);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task DeleteAsync_Found_DeletesSavesAndReturnsSuccess()
        {
            var category = new SkillCategory { Id = 4 };
            categoryRepo.GetByIdAsync(4).Returns(category);

            var result = await skillCategoryService.DeleteAsync(4);

            Assert.Equal(CategoryResult.Success, result);
            await categoryRepo.Received(1).DeleteAsync(category);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task GetAllAsync_ReturnsMappedCategories()
        {
            var entities = new List<SkillCategory> { new(), new() };
            var expected = new List<SkillCategoryDTO> { new(), new() };
            categoryRepo.GetAllAsync().Returns(entities);
            mapper.Map<ICollection<SkillCategoryDTO>>(entities).Returns(expected);

            Assert.Same(expected, await skillCategoryService.GetAllAsync());
        }
        [Fact]
        public async Task UpdateAsync_NotFound_ReturnsNotFound()
        {
            categoryRepo.GetByIdAsync(4).Returns(Task.FromResult<SkillCategory?>(null));

            var result = await skillCategoryService.UpdateAsync(4, new ManipulateSkillCategoryDTO { Name = "X" });

            Assert.Equal(CategoryResult.NotFound, result);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_NameTakenByAnotherCategory_ReturnsDuplicateAndKeepsOldName()
        {
            var category = new SkillCategory { Id = 4, Name = "Old" };
            categoryRepo.GetByIdAsync(4).Returns(category);
            categoryRepo.NameExistsAsync("Taken", 4).Returns(true);

            var result = await skillCategoryService.UpdateAsync(4, new ManipulateSkillCategoryDTO { Name = " Taken " });

            Assert.Equal(CategoryResult.Duplicate, result);
            Assert.Equal("Old", category.Name);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_Valid_UpdatesTrimmedNameAndSaves()
        {
            var category = new SkillCategory { Id = 4, Name = "Old" };
            categoryRepo.GetByIdAsync(4).Returns(category);
            categoryRepo.NameExistsAsync("New", 4).Returns(false);

            var result = await skillCategoryService.UpdateAsync(4, new ManipulateSkillCategoryDTO { Name = "  New " });

            Assert.Equal(CategoryResult.Success, result);
            Assert.Equal("New", category.Name);
            await uow.Received(1).SaveChangesAsync();
        }
    }
}
