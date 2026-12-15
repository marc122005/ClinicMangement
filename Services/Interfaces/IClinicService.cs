using ClinicMangementSystem.DTOs.Clinics;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken cancellationToken = default);
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CreateClinicDto> CreateAsync(CreateClinicDto createDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, UpdateClinicDto updateDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto statusDto, CancellationToken cancellationToken = default);
    }
}
