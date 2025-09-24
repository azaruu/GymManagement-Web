using AutoMapper;
using GymApp.Core.DTO.AttendenceDto;
using GymApp.Core.DTO.AttendenceDTO;
using GymApp.Core.DTO.MemberDTO;
using GymApp.Core.DTO.PaymentDTO;
using GymApp.Core.DTO.ProductDTO;
using GymApp.Core.DTO.WorkOutPlanDTO;
using GymApp.Core.Entities;


namespace GymApp.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
             
            CreateMap<Member, MembersDto>().ReverseMap();
            

            CreateMap<WorkOutPlanDto, WorkoutPlan>();
            CreateMap<WorkoutPlan, WorkOutPlanDto>();

            CreateMap<Member, MembersDto>()
             .ForMember(dest => dest.WorkoutPlans, opt => opt.MapFrom(src => src.WorkoutPlans));
            CreateMap<MemberReqDto, Member>().ReverseMap();
            CreateMap<Payment, PaymentDto>().ReverseMap();
            CreateMap<Payment, PaymentResponseDto>().ReverseMap();
            CreateMap<AttendenceReqDto, Attendence>();
           
            CreateMap<Attendence, AttendanceResDto>()
               
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.member.Name));



            CreateMap<ProductDto, ProductModel>().ReverseMap();
        }
    }
}
