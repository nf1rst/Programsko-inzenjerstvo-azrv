using AutoMapper;
using prog_ing_azrv.Server.DTOs.SkillCategory;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class SkillCategoryService : ISkillCategoryService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        public SkillCategoryService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }
        public async Task<CategoryResult> CreateAsync(ManipulateSkillCategoryDTO dto)
        {
            var name = dto.Name.Trim();
            if (await uow.SkillCategories.NameExistsAsync(name))
                return CategoryResult.Duplicate;

            await uow.SkillCategories.InsertAsync(new Models.SkillCategory { Name = name });
            await uow.SaveChangesAsync();
            return CategoryResult.Success;
        }

        public async Task<CategoryResult> DeleteAsync(int id)
        {
            SkillCategory category = await uow.SkillCategories.GetByIdAsync(id);
            if (category is null) throw new NoSuchInstanceException($"No category with the id {id}");

            await uow.SkillCategories.DeleteAsync(category);
            await uow.SaveChangesAsync();
            return CategoryResult.Success;
        }

        public async Task<ICollection<SkillCategoryDTO>> GetAllAsync()
        {
            var categories=await uow.SkillCategories.GetAllAsync();
            return mapper.Map<ICollection<SkillCategoryDTO>>(categories);
        }

        public async Task<CategoryResult> UpdateAsync(int id, ManipulateSkillCategoryDTO dto)
        {
            var category = await uow.SkillCategories.GetByIdAsync(id);
            if (category is null) return CategoryResult.NotFound;

            var name = dto.Name.Trim();
            if (await uow.SkillCategories.NameExistsAsync(name, id))
                return CategoryResult.Duplicate;

            category.Name = name;
            await uow.SaveChangesAsync();
            return CategoryResult.Success;
        }
    }
}
