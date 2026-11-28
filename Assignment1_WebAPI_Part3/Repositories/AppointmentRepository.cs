
using Microsoft.EntityFrameworkCore;
using Assignment1_WebAPI_Part3.Data;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AppointmentRepository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<Appointment>> GetAllAsync()
            => await _dbContext.Appointments.ToListAsync();

        public async Task<Appointment?> GetByIdAsync(int patientId, int doctorId)
            => await _dbContext.Appointments.FindAsync(patientId, doctorId);

        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
            await _dbContext.Appointments.AddAsync(appointment);
            await _dbContext.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> UpdateAsync(Appointment appointment)
        {
            var entity = await GetByIdAsync(
                appointment.Patientid,
                appointment.Doctorid);

            if (entity is null)
                return false;

            _dbContext.Appointments.Update(appointment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int patientId, int doctorId)
        {
            var entity = await GetByIdAsync(patientId, doctorId);

            if (entity is null)
                return false;

            _dbContext.Appointments.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
