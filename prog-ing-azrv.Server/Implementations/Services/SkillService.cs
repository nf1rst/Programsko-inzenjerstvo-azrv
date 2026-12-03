using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using prog_ing_azrv.Server.DTOs.Skills;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class SkillService : ISkillService
    {
        private readonly IUnitOfWork uow;
        private IMapper mapper;
        public SkillService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        public async Task<CreateSkillResult> CreateSkillAsync(ManipulateSkillDTO dto)
        {
            if (!await uow.Skills.CategoryExistsAsync(dto.SkillCategoryId)) return CreateSkillResult.InvalidCategory;
            if (await uow.Skills.NameExists(dto.Name.Trim())) return CreateSkillResult.Duplicate;

            await uow.Skills.InsertSkillAsync(new Skill
            {
                Name = dto.Name.Trim(),
                SkillCategoryID = dto.SkillCategoryId,
            });
            await uow.SaveChangesAsync();
            return CreateSkillResult.Created;
        }

        public async Task<bool> DeleteSkillByIdAsync(int id)
        {
            var skill = await uow.Skills.GetByIdAsync(id);
            if (skill is null) return false;
            await uow.Skills.DeleteSkillAsync(skill);
            await uow.SaveChangesAsync();
            return true;
        }

        public async Task<ICollection<SkillDTO>> GetAllSkillsAsync()
        {
            var skills = await uow.Skills.GetAllSkillsWithCategoriesAsync();
            return mapper.Map<ICollection<SkillDTO>>(skills);
        }

        public async Task InsertSkillAsync(SkillDTO skillDTO)
        {
            Skill skill = new Skill() { Name = skillDTO.Name, SkillCategoryID = 1}; //placeholder
            await uow.Skills.InsertSkillAsync(skill);
        }
    }
}
