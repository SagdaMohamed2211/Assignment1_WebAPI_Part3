using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Data.Configrations
{
    public class PatientConfigration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            
            builder.HasKey(p => p.id);

            
            builder.Property(p => p.id)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.DateOfBirth)
                .IsRequired();

            
            builder.ToTable("Patients");

            
            builder.HasMany(p => p.Appointments)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.Patientid)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
