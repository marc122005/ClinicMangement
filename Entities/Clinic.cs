namespace ClinicMangementSystem.Entities
{
    public class Clinic : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    }
}
