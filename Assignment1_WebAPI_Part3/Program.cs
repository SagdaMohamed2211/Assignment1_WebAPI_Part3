using Assignment1_WebAPI_Part3.Data;
using Assignment1_WebAPI_Part3.Helper;
using Assignment1_WebAPI_Part3.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.DependencyInjection;

using AutoMapper;



namespace Assignment1_WebAPI_Part3
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Server=localhost\\SAGDA;Database=Assignment1-Part3;Trusted_Connection=True;TrustServerCertificate=True;";

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<DoctorProfile>();
                cfg.AddProfile<PatientProfile>();
            });

            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

            var app = builder.Build();

            #region session2
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
                using var dbContext = services.GetRequiredService<ApplicationDbContext>();
                await dbContext.Database.MigrateAsync();
                await HealthCareSeeder.SeedAsync(services, dbContext);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, ex?.Message ?? ex?.InnerException?.Message);
            }
            #endregion

            #region Session4

            #region Inline-Middlewares
            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Work that can write to the response. (1)");
            //    await next.Invoke(context);
            //    Console.WriteLine("Work that doesn't write to the response. (1)");
            //});

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Work that can write to the response. (2)");
            //    await next.Invoke(context);
            //    Console.WriteLine("Work that doesn't write to the response. (2)");
            //});

            //app.Run(async context =>
            //{
            //    await context.Response.WriteAsync("Hello world!");
            //});

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("This statement isn't reached. (3)");
            //    await next.Invoke(context);
            //    Console.WriteLine("This statement isn't reached. (3)");
            //});
            #endregion

            #endregion

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();

        }
    }
}
