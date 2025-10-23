using AutoMapper;
using Contract.AIChats;
using Contract.AppConfigs;
using Contract.AppHistories;
using Contract.Departments;
using Contract.DomainCheckDailys;
using Contract.FootballSchedules;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.IssuingAgencys;
using Contract.Mainsites;
using Contract.Positions;
using Contract.TelegramBot;
using Core.Helper;
using Domain.AIChat;
using Domain.AppConfigs;
using Domain.AppHistories;
using Domain.Departments;
using Domain.DomainCheckDailys;
using Domain.FootballSchedules;
using Domain.GreetingCards;
using Domain.Identity.Roles;
using Domain.Identity.Users;
using Domain.IssuingAgencys;
using Domain.Positions;
using Domain.Mainsites;
using Domain.TelegramBots;
using Domain.SeoKpiWeights;
using Contract.SeoKpiWeights;
using Contract.Keywords;

namespace Application
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Mainsite, MainsiteDto>().ReverseMap();
            CreateMap<FootballSchedule, FootballScheduleDto>().ReverseMap();
            CreateMap<TelegramContentGroup, TelegramContentGroupDto>().ReverseMap();
            
            CreateMap<AppConfig, AppConfigDto>().ReverseMap();

            CreateMap<AppHistoryDto, AppHistory>();
            CreateMap<AppHistory, AppHistoryDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => (src.User.FirstName + " " + src.User.LastName).Trim())
                );
            CreateMap<CreateUpdateAppHistoryDto, AppHistory>().ReverseMap();


            CreateMap<UserWithNavigationProperties, UserWithNavigationPropertiesDto>().ReverseMap();
            CreateMap<CreateUserDto, User>().ReverseMap();
            CreateMap<UpdateUserDto, User>().ReverseMap();
            CreateMap<UpdateUserProfileRequestDto, User>().ReverseMap();
            CreateMap<CreateUpdateUseDto, CreateUserDto>();
            CreateMap<CreateUpdateUseDto, UpdateUserDto>();
            CreateMap<User, UserDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.LastName} {src.FirstName}")
                );
            CreateMap<User, UserIdentityDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.LastName} {src.FirstName}")
                ).ForMember(
                    dest => dest.PositionName,
                    opt => opt.MapFrom(src => src.Position != null ? src.Position.Name : "")
                );
            CreateMap<CreateUpdateUseDto, User>().ReverseMap();
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<RoleDto, CreateUpdateRoleDto>().ReverseMap();
            CreateMap<Role, CreateUpdateRoleDto>().ReverseMap();

            CreateMap<Position, PositionDto>().ReverseMap();
            CreateMap<CreateUpdatePositionDto, Position>().ReverseMap();

            CreateMap<Department, DepartmentDto>().ReverseMap();
            CreateMap<CreateUpdateDepartmentDto, Department>().ReverseMap();


            CreateMap<IssuingAgency, IssuingAgencyDto>().ReverseMap();
            CreateMap<CreateUpdateIssuingAgencyDto, IssuingAgency>().ReverseMap();
            CreateMap<UserIdentity, UserIdentityDto>().ReverseMap();
            CreateMap<GreetingCard, GreetingCard>();

            // Seo KPI Weights
            CreateMap<SeoKpiWeight, SeoKpiWeightDto>().ReverseMap();
            CreateMap<CreateUpdateSeoKpiWeightDto, SeoKpiWeight>().ReverseMap();

            // AI Chat mappings
            CreateMap<AIChat, AIChatDto>().ReverseMap();
            CreateMap<CreateAIChatDto, AIChat>().ReverseMap();



            // Keywords
            CreateMap<Domain.Keywords.Keyword, KeywordDto>().ReverseMap();
            CreateMap<CreateUpdateKeywordDto, Domain.Keywords.Keyword>().ReverseMap();
            CreateMap<Domain.Keywords.KeywordMonthlyMetric, KeywordMonthlyMetricDto>().ReverseMap();
            CreateMap<CreateUpdateKeywordMonthlyMetricDto, Domain.Keywords.KeywordMonthlyMetric>().ReverseMap();
            CreateMap<Domain.Keywords.UserKeywordSelection, UserKeywordSelectionDto>().ReverseMap();
            CreateMap<CreateUpdateUserKeywordSelectionDto, Domain.Keywords.UserKeywordSelection>().ReverseMap();
        }
    }
}