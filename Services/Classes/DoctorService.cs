using AutoMapper;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Inrerfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class DoctorService(IGenericRepository<Clinic, int> DoctorRepository, IMapper mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllClinicsAsync(CancellationToken ct = default)
        {
            var doctors = await DoctorRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);

        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var doctor = await DoctorRepository.GetByIdAsync(id, cancellationToken);
            return mapper.Map<DoctorDto?>(doctor);
        }
        public async Task<CreateDoctorDto> CreateAsync(CreateDoctorDto createDto, CancellationToken ct = default)
        {
            var doctor = mapper.Map<Clinic>(createDto);
            await DoctorRepository.AddAsync(doctor, ct);
            return mapper.Map<CreateDoctorDto>(doctor);
        }
        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDto, CancellationToken cancellationToken = default)
        {
            var doctor = await DoctorRepository.GetByIdAsync(id, cancellationToken);
            if (doctor is null) return false;

            mapper.Map(updateDto, doctor);
            return await DoctorRepository.UpdateAsync(doctor, cancellationToken) > 0;

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var clinic = await DoctorRepository.GetByIdAsync(id, cancellationToken);
            if (clinic is null) return false;

            return await DoctorRepository.DeleteAsync(clinic, cancellationToken) > 0;
        }


    }
}
