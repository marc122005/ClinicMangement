using ClinicMangementSystem.Entities.Enums;

namespace ClinicMangementSystem.Entities
{
    public class Doctor : BaseEntity<int>
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public Title Title { get; set; }
        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
        public Clinic clinic { get; set; } = null!;
    }
}
