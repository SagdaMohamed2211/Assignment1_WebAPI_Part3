
using Microsoft.EntityFrameworkCore;
using Assignment1_WebAPI_Part3.Data;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public PatientRepository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<Patient>> GetAllAsync()
            => await _dbContext.Patients.ToListAsync();

        public async Task<Patient?> GetByIdAsync(int id)
            => await _dbContext.Patients.FindAsync(id);

        public async Task<Patient> CreateAsync(Patient patient)
        {
            await _dbContext.Patients.AddAsync(patient);
            await _dbContext.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            var entity = await GetByIdAsync(patient.id);

            if (entity is null)
                return false;

            _dbContext.Patients.Update(patient);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity is null)
                return false;

            _dbContext.Patients.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
