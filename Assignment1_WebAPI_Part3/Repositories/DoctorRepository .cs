
using Microsoft.EntityFrameworkCore;
using Assignment1_WebAPI_Part3.Data;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public DoctorRepository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<Doctor>> GetAllAsync()
            => await _dbContext.Doctors.ToListAsync();

        public async Task<Doctor?> GetByIdAsync(int id)
            => await _dbContext.Doctors.FindAsync(id);

        public async Task<Doctor> CreateAsync(Doctor doctor)
        {
            await _dbContext.Doctors.AddAsync(doctor);
            await _dbContext.SaveChangesAsync();
            return doctor;
        }

        public async Task<bool> UpdateAsync(Doctor doctor)
        {
            var entity = await GetByIdAsync(doctor.id);

            if (entity is null)
                return false;

            _dbContext.Doctors.Update(doctor);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity is null)
                return false;

            _dbContext.Doctors.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
