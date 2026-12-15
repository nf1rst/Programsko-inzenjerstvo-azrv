using AutoMapper;
using prog_ing_azrv.Server.DTOs.Advertisements;
using prog_ing_azrv.Server.DTOs.Location;
using prog_ing_azrv.Server.DTOs.Meetings;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.DTOs.SkillCategory;
using prog_ing_azrv.Server.DTOs.Skills;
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

            CreateMap<UserUser, UserUserDTO>()
                .ForMember(dest => dest.FirstUserUsername, opt => opt.MapFrom(src => src.FirstUser.UserName))
                .ForMember(dest => dest.SecondUserUsername, opt => opt.MapFrom(src => src.SecondUser.UserName));

            CreateMap<Advertisement, AdDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserSkill.User.UserName))
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.UserSkill.Skill.Name))
                .ForMember(dest => dest.Mode, opt => opt.MapFrom(src => src.Mode.ToString()))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.UserSkill.Skill.SkillCategory.Name))
                .ForMember(dest => dest.SkillId, opt => opt.MapFrom(src => src.UserSkill.SkillID))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserSkill.UserID))
                .ForMember(dest=>dest.Location, opt=>opt.MapFrom(src=>src.Location.Address));

            CreateMap<SkillCategory, SkillCategoryDTO>();

            CreateMap<Location, LocationDTO>();

            CreateMap<MeetingRequest, MeetingRequestDTO>()
                .ForMember(dest=>dest.AdId, opt=>opt.MapFrom(src=>src.Advertisement.Id))
                .ForMember(dest=>dest.SkillName, opt=>opt.MapFrom(src=>src.Advertisement.UserSkill.Skill.Name))
                .ForMember(dest => dest.Mode, opt => opt.MapFrom(src => src.Advertisement.Mode.ToString()))
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Advertisement.UserSkill.User.UserName))
                .ForMember(dest => dest.RequesterName, opt => opt.MapFrom(src => src.Requester.UserName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.MeetingRequestStatus.ToString()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));


            CreateMap<MeetingReview, MeetingReviewDTO>();
        }
    }
}
