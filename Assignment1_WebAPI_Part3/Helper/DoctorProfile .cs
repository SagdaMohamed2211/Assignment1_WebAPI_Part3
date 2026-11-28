using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorReadDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.id));

            CreateMap<DoctorCreateDto, Doctor>();

            CreateMap<DoctorUpdateDto, Doctor>();
        }
    }
}