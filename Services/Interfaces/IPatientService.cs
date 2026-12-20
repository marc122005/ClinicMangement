using ClinicMangementSystem.DTOs.Patients;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PatientDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PatientDto> CreateAsync(CreatePatientDto createDto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, UpdatePatientDto updateDto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
