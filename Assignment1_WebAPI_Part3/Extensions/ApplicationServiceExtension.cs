
using Microsoft.EntityFrameworkCore;
using Assignment1_WebAPI_Part3.Data;
using Assignment1_WebAPI_Part3.Helper;
using Assignment1_WebAPI_Part3.Repositories;
using Assignment1_WebAPI_Part3.Middlewares;
using Assignment1_WebAPI_Part3.Services;

namespace Assignment1_WebAPI_Part3.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // AutoMapper
            // AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<PatientProfile>();
                cfg.AddProfile<DoctorProfile>();
                cfg.AddProfile<AppointmentProfile>();
            });

            // Repositories
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();

            // Middlewares
            services.AddTransient<RequestIdHeaderMiddleware>();

            return services;
        }
    }
}
