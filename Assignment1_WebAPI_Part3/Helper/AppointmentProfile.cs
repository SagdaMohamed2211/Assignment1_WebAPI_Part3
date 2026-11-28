using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentReadDto>();

            CreateMap<AppointmentCreateDto, Appointment>();

            CreateMap<AppointmentUpdateDto, Appointment>();
        }
    }
}