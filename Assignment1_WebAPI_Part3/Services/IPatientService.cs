
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Results;

namespace Assignment1_WebAPI_Part3.Services
{
    public interface IPatientService
    {
        Task<GenericResult<IEnumerable<PatientReadDto>>> GetAllAsync();
        Task<GenericResult<PatientReadDto>> GetByIdAsync(int id);
        Task<GenericResult<PatientReadDto>> CreateAsync(PatientCreateDto dto);
        Task<GenericResult<bool>> UpdateAsync(int id, PatientUpdateDto dto);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
