using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientReadDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.id));

            CreateMap<PatientCreateDto, Patient>();
            CreateMap<PatientUpdateDto, Patient>();
        }
    }
}

