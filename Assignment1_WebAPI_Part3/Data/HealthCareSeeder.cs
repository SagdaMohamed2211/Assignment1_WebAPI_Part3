
using System.Text.Json;
using Assignment1_WebAPI_Part3.Entities;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_WebAPI_Part3.Data
{
    public static class HealthCareSeeder
    {
        private class AppointmentSeedDto
        {
            public string PatientName { get; set; } = string.Empty;
            public string DoctorName { get; set; } = string.Empty;
            public DateTime AppointmentDate { get; set; }
        }

        public static async Task SeedAsync(IServiceProvider services, ApplicationDbContext dbContext)
        {
            // Seed Patients
            if (!dbContext.Patients.Any())
            {
                var patientsData = File.ReadAllText("C:\\Users\\LOQ\\source\\repos\\Assignment1_WebAPI_Part3\\Assignment1_WebAPI_Part3\\Data\\Seeding\\Patients.json");
                var patients = JsonSerializer.Deserialize<List<Patient>>(patientsData);

                if (patients is null)
                    return;

                await dbContext.Patients.AddRangeAsync(patients);
                await dbContext.SaveChangesAsync();
            }

            // Seed Doctors
            if (!dbContext.Doctors.Any())
            {
                var doctorsData = File.ReadAllText("C:\\Users\\LOQ\\source\\repos\\Assignment1_WebAPI_Part3\\Assignment1_WebAPI_Part3\\Data\\Seeding\\Doctors.json");
                var doctors = JsonSerializer.Deserialize<List<Doctor>>(doctorsData);

                if (doctors is null)
                    return;

                await dbContext.Doctors.AddRangeAsync(doctors);
                await dbContext.SaveChangesAsync();
            }

            // Seed Appointments
            if (!dbContext.Appointments.Any())
            {
                var appointmentsData = File.ReadAllText("C:\\Users\\LOQ\\source\\repos\\Assignment1_WebAPI_Part3\\Assignment1_WebAPI_Part3\\Data\\Seeding\\Appointments.json");
                var appointmentSeeds = JsonSerializer.Deserialize<List<AppointmentSeedDto>>(appointmentsData);

                if (appointmentSeeds is null || appointmentSeeds.Count == 0)
                    return;

                foreach (var appointmentSeed in appointmentSeeds)
                {
                    var patient = await dbContext.Patients
                        .FirstOrDefaultAsync(p => p.Name == appointmentSeed.PatientName);

                    var doctor = await dbContext.Doctors
                        .FirstOrDefaultAsync(d => d.Name == appointmentSeed.DoctorName);

                    if (patient is null || doctor is null)
                        continue;

                    var appointment = new Appointment
                    {
                        Patientid = patient.id,
                        Doctorid = doctor.id,
                        AppointmentDate = appointmentSeed.AppointmentDate,
                        Patient = patient,
                        Doctor = doctor
                    };

                    await dbContext.Appointments.AddAsync(appointment);
                }

                await dbContext.SaveChangesAsync();
            }
        }
    }
}
