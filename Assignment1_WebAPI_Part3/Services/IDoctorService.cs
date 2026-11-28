
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Results;

namespace Assignment1_WebAPI_Part3.Services
{
    public interface IDoctorService
    {
        Task<GenericResult<IEnumerable<DoctorReadDto>>> GetAllAsync();
        Task<GenericResult<DoctorReadDto>> GetByIdAsync(int id);
        Task<GenericResult<DoctorReadDto>> CreateAsync(DoctorCreateDto dto);
        Task<GenericResult<bool>> UpdateAsync(int id, DoctorUpdateDto dto);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
