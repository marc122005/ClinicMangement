using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Inrerfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class ClinicService(
        IGenericRepository<Clinic, int> clinicRepository,
        IMapper mapper
        ) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken cancellationToken = default)
        { 
            var clinics = await clinicRepository.GetAllAsync(cancellationToken);
            return mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, cancellationToken);
            return mapper.Map<ClinicDto?>(clinic);
        }

        public async Task<CreateClinicDto> CreateAsync(CreateClinicDto createDto, CancellationToken ct = default)
        {
            var clinic = mapper.Map<Clinic>(createDto);
            await clinicRepository.AddAsync(clinic, ct);
            return mapper.Map<CreateClinicDto>(clinic);
        }
        public async Task<bool> UpdateAsync(int id ,UpdateClinicDto updateDto, CancellationToken cancellationToken = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, cancellationToken);
            if(clinic is null) return false;

            mapper.Map(updateDto, clinic);
            return await clinicRepository.UpdateAsync(clinic, cancellationToken) > 0;
            
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, cancellationToken);
            if (clinic is null) return false;

            return await clinicRepository.DeleteAsync(clinic, cancellationToken) > 0;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto statusDto, CancellationToken cancellationToken = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, cancellationToken);
            if (clinic is null) return false;

            clinic.IsActive = statusDto.IsActive;
            return await clinicRepository.UpdateAsync(clinic, cancellationToken) > 0;
        }
    }
}
