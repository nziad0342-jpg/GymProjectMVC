using AutoMapper;
using WebApplication2.Entities;
using WebApplication2.View_Model.Member;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        public void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Country}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Status))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().EndDate.ToString()));




        }
    }
}
