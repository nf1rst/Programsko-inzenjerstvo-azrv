using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prog_ing_azrv.Server.DTOs.SkillCategory;
using prog_ing_azrv.Server.Interfaces.Services;

namespace prog_ing_azrv.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="User, Admin")]
    public class SkillCategoryController : ControllerBase
    {
        private readonly ISkillCategoryService skillCategoryService;
        public SkillCategoryController(ISkillCategoryService skillCategoryService) { this.skillCategoryService = skillCategoryService; }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll() => Ok(await skillCategoryService.GetAllAsync());

        [Authorize(Roles ="Admin")]
        [HttpPost("/create")]
        public async Task<IActionResult> Create(ManipulateSkillCategoryDTO dto)
        {
            await skillCategoryService.CreateAsync(dto);
            return Created();
        }
        [Authorize(Roles ="Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, ManipulateSkillCategoryDTO dto) =>
        await skillCategoryService.UpdateAsync(id, dto) switch
        {
            CategoryResult.Success => NoContent(),
            CategoryResult.NotFound => NotFound(),
            CategoryResult.Duplicate => Conflict("Category with this name already exists."),
            _ => BadRequest()
        };


        [Authorize(Roles ="Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await skillCategoryService.DeleteAsync(id);
            return NoContent();
        }

    }
}
