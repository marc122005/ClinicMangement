using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class DoctorConfiguration :
        IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            // Table
            builder.ToTable("Doctors");

            // Primary Key
            builder.HasKey(d => d.Id);

            // FullName
            builder.Property(d => d.FullName)
                .IsRequired()
                .HasMaxLength(100);

            // Email
            builder.Property(d => d.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(d => d.Email)
                .IsUnique();

            // Phone
            builder.Property(d => d.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(d => d.Phone)
                .IsUnique();

            // Title
            builder.Property(d => d.Title)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Relationship: Clinic 1 : Many Doctors
            builder.HasOne(d => d.clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(d => d.ClinicId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}