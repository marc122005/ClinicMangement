using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace ClinicMangementSystem.Contexts
{
    public class ClinicDBContext(DbContextOptions<ClinicDBContext> options) : DbContext(options)
    {
        public DbSet<Clinic> Clinics { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
