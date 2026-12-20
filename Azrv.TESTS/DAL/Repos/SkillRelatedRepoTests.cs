using prog_ing_azrv.Server.Implementations.Repos;
using prog_ing_azrv.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL.Repos
{
    public class SkilldRepoTests
    {
        [Fact]
        public async Task Insert_GetAll_GetById_Delete_Work()
        {
            using var ctx = Db.Create();
            var repo = new SkillCategoryRepo(ctx);

            await repo.InsertAsync(new SkillCategory { Name = "Music" });
            await ctx.SaveChangesAsync();
            ctx.ChangeTracker.Clear();

            var all = await repo.GetAllAsync();
            var cat = await repo.GetByIdAsync(all.Single().Id);
            Assert.Equal("Music", cat!.Name);
            Assert.Null(await repo.GetByIdAsync(999));

            await repo.DeleteAsync(cat);
            await ctx.SaveChangesAsync();
            Assert.Empty(await repo.GetAllAsync());
        }

        [Fact]
        public async Task HasSkillsAsync_TrueOnlyWhenCategoryHasSkills()
        {
            using var ctx = Db.Create();
            var withSkill = new SkillCategory { Name = "A" };
            var empty = new SkillCategory { Name = "B" };
            await ctx.SeedAsync(withSkill, empty, new Skill { Name = "s", SkillCategoryID = 0 });
            ctx.ChangeTracker.Clear();
            var a = ctx.SkillCategory.First(c => c.Name == "A");
            ctx.Skills.First().SkillCategoryID = a.Id;
            await ctx.SaveChangesAsync();
            var repo = new SkillCategoryRepo(ctx);

            Assert.True(await repo.HasSkillsAsync(a.Id));
            Assert.False(await repo.HasSkillsAsync(ctx.SkillCategory.First(c => c.Name == "B").Id));
        }

        [Fact]
        public async Task NameExistsAsync_FindsExactName()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new SkillCategory { Name = "Music" });
            var repo = new SkillCategoryRepo(ctx);

            Assert.True(await repo.NameExistsAsync("Music"));
            Assert.False(await repo.NameExistsAsync("Sport"));
        }

        [Fact]
        public async Task NameExistsAsync_ExcludeIdIsIgnored()
        {
            using var ctx = Db.Create();
            var cat = new SkillCategory { Name = "Music" };
            await ctx.SeedAsync(cat);

            Assert.True(await new SkillCategoryRepo(ctx).NameExistsAsync("Music", cat.Id));
        }
    }
    public class SkillCategoryRepoTests
    {
        [Fact]
        public async Task InsertSkillAsync_PersistsAfterSave()
        {
            using var ctx = Db.Create();

            await new SkillRepo(ctx).InsertSkillAsync(new Skill { Name = "guitar" });
            await ctx.SaveChangesAsync();

            Assert.Single(ctx.Skills);
        }

        [Fact]
        public async Task GetAllSkillsWithCategoriesAsync_IncludesCategory()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Skill { Name = "guitar", SkillCategory = new SkillCategory { Name = "Music" } });

            var result = await new SkillRepo(ctx).GetAllSkillsWithCategoriesAsync();

            Assert.Equal("Music", result.Single().SkillCategory.Name);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAll()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Skill { Name = "a" }, new Skill { Name = "b" });

            Assert.Equal(2, (await new SkillRepo(ctx).GetAllAsync()).Count);
        }

        [Fact]
        public async Task GetByIdAsync_And_ExistsAsync()
        {
            using var ctx = Db.Create();
            var s = new Skill { Name = "a" };
            await ctx.SeedAsync(s);
            var repo = new SkillRepo(ctx);

            Assert.NotNull(await repo.GetByIdAsync(s.Id));
            Assert.Null(await repo.GetByIdAsync(999));
            Assert.True(await repo.ExistsAsync(s.Id));
            Assert.False(await repo.ExistsAsync(999));
        }

        [Fact]
        public async Task GetSkillWithDetailsByNameAsync_FindsByName()
        {
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Skill { Name = "guitar" });

            Assert.NotNull(await new SkillRepo(ctx).GetSkillWithDetailsByNameAsync("guitar"));
        }

        [Fact]
        public async Task CategoryExistsAsync_TrueOnlyForExistingCategory()
        {
            using var ctx = Db.Create();
            var cat = new SkillCategory { Name = "Music" };
            await ctx.SeedAsync(cat);
            var repo = new SkillRepo(ctx);

            Assert.True(await repo.CategoryExistsAsync(cat.Id));
            Assert.False(await repo.CategoryExistsAsync(999));
        }

        [Fact]
        public async Task NameExists_LowercasesTheSearchedName()
        {
            // Documents current behavior (see notes): only already-lowercase stored names can match
            using var ctx = Db.Create();
            await ctx.SeedAsync(new Skill { Name = "guitar" }, new Skill { Name = "Chess" });
            var repo = new SkillRepo(ctx);

            Assert.True(await repo.NameExists("GUITAR"));   // lowercased -> "guitar" matches
            Assert.False(await repo.NameExists("Chess"));   // lowercased -> "chess" != "Chess" (InMemory is case-sensitive)
        }

        [Fact]
        public async Task DeleteSkillAsync_RemovesAfterSave()
        {
            using var ctx = Db.Create();
            var s = new Skill { Name = "a" };
            await ctx.SeedAsync(s);
            var repo = new SkillRepo(ctx);

            await repo.DeleteSkillAsync((await repo.GetByIdAsync(s.Id))!);
            await ctx.SaveChangesAsync();

            Assert.Empty(ctx.Skills);
        }
    }
}
