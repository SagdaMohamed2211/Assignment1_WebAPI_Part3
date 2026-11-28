
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Repositories
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<Doctor>> GetAllAsync();

        Task<Doctor?> GetByIdAsync(int id);

        Task<Doctor> CreateAsync(Doctor doctor);

        Task<bool> UpdateAsync(Doctor doctor);

        Task<bool> DeleteAsync(int id);
    }
}
