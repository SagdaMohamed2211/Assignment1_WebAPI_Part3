
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Repositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient?> GetByIdAsync(int id);

        Task<Patient> CreateAsync(Patient patient);

        Task<bool> UpdateAsync(Patient patient);

        Task<bool> DeleteAsync(int id);
    }
}
