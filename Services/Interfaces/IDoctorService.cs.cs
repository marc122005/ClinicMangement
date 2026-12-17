

using ClinicManagementSystem.DTOs.Doctor;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IDoctorService 
    {
        Task<IEnumerable<DoctorDto>> GetAllClinicsAsync(CancellationToken cancellationToken = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CreateDoctorDto> CreateAsync(CreateDoctorDto createDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
