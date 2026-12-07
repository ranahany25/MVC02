using AutoMapper;
using AutoMapper.Execution;
using Microsoft.Extensions.Options;
using MVC02.Entities;
using MVC02.ViewModels.Members;
using MVC02.ViewModels.Membership;
using MVC02.ViewModels.Trainers;
using Member = MVC02.Entities.Member;
using Trainer = MVC02.Entities.Trainer;

namespace MVC02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
        }
        private void MapMember()
        {
            // from member to memberViewModel
            CreateMap<Member, MemberViewModel>()
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.HierDate, opt => opt.MapFrom(_ => DateTime.Today))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            // From Member To MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            // From Member To MemberDeatilsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.Street}-{s.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Any() ? s.MemberSubscriptions.First().Plan.Name : null))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberSubscriptions.Any() ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberSubscriptions.Any() ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());

            // From CreateMemberViewModel To Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
            // From UpdateMemberViewModel To Member
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, O => O.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
