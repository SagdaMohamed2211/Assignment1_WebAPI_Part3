
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Results;

namespace Assignment1_WebAPI_Part3.Services
{
    public interface IAppointmentService
    {
        Task<GenericResult<IEnumerable<AppointmentReadDto>>> GetAllAsync();
        Task<GenericResult<AppointmentReadDto>> GetByIdAsync(int patientId, int doctorId);
        Task<GenericResult<AppointmentReadDto>> CreateAsync(AppointmentCreateDto dto);
        Task<GenericResult<bool>> UpdateAsync(int patientId, int doctorId, AppointmentUpdateDto dto);
        Task<GenericResult<bool>> DeleteAsync(int patientId, int doctorId);
    }
}
