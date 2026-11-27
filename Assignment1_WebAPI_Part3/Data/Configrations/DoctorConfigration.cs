using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Assignment1_WebAPI_Part3.Entities;

namespace Assignment1_WebAPI_Part3.Data.Configrations
{
    public class DoctorConfigration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            
            builder.HasKey(d => d.id);

            
            builder.Property(d => d.id)
                .ValueGeneratedOnAdd();

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(d => d.Specialization)
                .IsRequired()
                .HasMaxLength(200);

            
            builder.ToTable("Doctors");

            
            builder.HasMany(d => d.Appointments)
                .WithOne(a => a.Doctor)
                .HasForeignKey(a => a.Doctorid)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
