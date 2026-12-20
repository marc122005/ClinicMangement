using ClinicMangementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicMangementSystem.DTOs.Patients
{
    public class CreatePatientDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [EmailAddress]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        public DateOnly? DateOfBirth { get; set; }

        [Required]
        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }
    }
}
