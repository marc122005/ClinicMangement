using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicMangementSystem.Configrations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(p => p.Phone)
                .IsUnique();

            // Optional, but unique when provided (EF adds the "IS NOT NULL" filter automatically)
            builder.Property(p => p.Email)
                .HasMaxLength(100);

            builder.HasIndex(p => p.Email)
                .IsUnique();

            builder.Property(p => p.DateOfBirth)
                .IsRequired();

            builder.Property(p => p.Gender)
                .HasConversion<string>()
                .HasMaxLength(10);
        }
    }
}
