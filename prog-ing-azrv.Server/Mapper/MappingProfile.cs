using AutoMapper;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.DTOs.SkillCategory;
using prog_ing_azrv.Server.DTOs.Skills;
using prog_ing_azrv.Server.DTOs.UserSkill;
using prog_ing_azrv.Server.DTOs.UserUser;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Mapper
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            CreateMap<Skill, SkillDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.SkillCategory.Name));


            CreateMap<UserSkill, UserSkillDTO>()
                .ForMember(dest => dest.UserUsername, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.WantedStatus.Name))
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill.Name))
                .ForMember(dest => dest.SkillLevel, opt => opt.MapFrom(src => src.SkillLevel.Name));

            CreateMap<UserUser, UserUserDTO>()
                .ForMember(dest => dest.FirstUserUsername, opt => opt.MapFrom(src => src.FirstUser.UserName))
                .ForMember(dest => dest.SecondUserUsername, opt => opt.MapFrom(src => src.SecondUser.UserName));

            CreateMap<Advertisement, AdDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserSkill.User.UserName))
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.UserSkill.Skill.Name))
                .ForMember(dest => dest.Mode, opt => opt.MapFrom(src => src.Mode.ToString()))
                .ForMember(dest => dest.SkillId, opt => opt.MapFrom(src => src.UserSkill.SkillID))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserSkill.UserID));

            CreateMap<SkillCategory, SkillCategoryDTO>();
        }
    }
}
