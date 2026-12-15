using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicMangementSystem.Configrations
{
    public class ClinicConfigration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Name).IsUnique();
            builder.Property(c => c.Specialty).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Location).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Phone).IsRequired().HasMaxLength(15);
        }
    }
}
