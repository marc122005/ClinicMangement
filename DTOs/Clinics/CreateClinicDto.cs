namespace ClinicMangementSystem.DTOs.Clinics
{
    public class CreateClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string location { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }
}
