using System.ComponentModel.DataAnnotations;

namespace prog_ing_azrv.Server.DTOs.SkillCategory
{
    public class ManipulateSkillCategoryDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = "";
    }
}
