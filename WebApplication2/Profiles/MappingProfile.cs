using AutoMapper;
using WebApplication2.Entities;
using WebApplication2.View_Model.Member;
using WebApplication2.View_Model.Memberships;
using WebApplication2.View_Model.Sessions;
using WebApplication2.View_Model.Trainer;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
            MapSession();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Street}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Status))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().EndDate.ToString()));


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street

                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialty, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.City} - {s.Address.Street}"));
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialty, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Street}"))
                .ForMember(dest => dest.Sessions, options => options.MapFrom(src => src.Sessions.FirstOrDefault().CreatedAt.ToString()))
                .ForMember(dest => dest.HireDate, options => options.MapFrom(src => src.HireDate.ToString("yyyy-MM-dd")));
                

            CreateMap<CreateTrainerViewModel, Trainer>()
                 .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                 {
                     BuildingNumber = src.BuildingNumber,
                     City = src.City,
                     Street = src.Street
                 }))
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.speacialty))
                .ForMember(dest => dest.HireDate, options => options.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedAt, options => options.MapFrom(src => DateTime.Now));
     




            CreateMap<Trainer, UpdateTrainerViewModel>()
               .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
               .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
               .ForMember(d => d.speacialty, o => o.MapFrom(s => s.Specialities));


            CreateMap<UpdateTrainerViewModel, Trainer>()
             .ForMember(dest => dest.Name, options => options.Ignore())
             .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.speacialty))
             .AfterMap((src, dest) => 
             {
                 dest.Address.BuildingNumber = src.BuildingNumber;
                 dest.Address.City = src.City;
                 dest.Address.Street = src.Street;
                 dest.UpdatedAt = DateTime.Now;
             });

            
        }
        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name));
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, options => options.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Description, options => options.MapFrom(src => src.Dscription))
                .ForMember(dest => dest.Status, options => options.MapFrom(src => src.StartDate > DateTime.Now ? "Upcoming"
                                                                                : src.EndDate > DateTime.Now ? "Ongoing"
                                                                                : "Completed"))
                .ForMember(dest => dest.TimeRangeDisplay, options => options.MapFrom(src => $"{src.StartDate:hh:mm tt} - {src.EndDate:hh:mm tt}"));
            CreateMap<Trainer, TrainerSelectListViewModel>();
        }

    }
}
