using AutoMapper;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            Membership();
        }
        private void MapMember() 
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBirth.ToString()))
                .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().Plan.Name : null))
                .ForMember(d => d.MembershipStatus, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().Status : null))
                .ForMember(d => d.MembershipStartDate, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().StartDate.ToString() : null))
                .ForMember(d => d.MembershipEndDate, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().EndDate.ToString() : null));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, opt => opt.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, opt => opt.MapFrom(s => s.Address.City));
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address()
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                })
                ;
        }
        private void Membership() 
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(d=>d.MemberName, opt => opt.MapFrom(s=>s.Member.Name))
                .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Plan.Name))
                ;

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

    }
}
