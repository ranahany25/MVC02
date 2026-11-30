using AutoMapper;
using AutoMapper.Execution;
using Microsoft.Extensions.Options;
using MVC02.Entities;
using MVC02.ViewModels.Members;
using Member = MVC02.Entities.Member;

namespace MVC02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            // from member to memberViewModel
            CreateMap<Member, MemberViewModel>()
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

        }
    }
}
