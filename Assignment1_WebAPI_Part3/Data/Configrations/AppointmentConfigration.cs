using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Data.Configrations
{
    public class AppointmentConfigration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            
            builder.HasKey(a => new { a.Patientid, a.Doctorid });

            
            builder.Property(a => a.Patientid)
                .IsRequired();

            builder.Property(a => a.Doctorid)
                .IsRequired();

            builder.Property(a => a.AppointmentDate)
                .IsRequired();

            
            builder.ToTable("Appointments");

            
            builder.HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.Patientid)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.Doctorid)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
