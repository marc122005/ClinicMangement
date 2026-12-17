using ClinicMangementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.DTOs.Doctor
{
    public class CreateDoctorDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        public Title Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Required]
        public int ClinicId { get; set; }
    }
}