using AutoMapper;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Exceptions;
using ClinicMangementSystem.Repositories.Inrerfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class DoctorService(
        IGenericRepository<Doctor, int> DoctorRepository,
        IGenericRepository<Clinic, int> clinicRepository,
        IMapper mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await DoctorRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);

        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var doctor = await DoctorRepository.GetByIdAsync(id, cancellationToken);
            return mapper.Map<DoctorDto?>(doctor);
        }
        public async Task<DoctorDto> CreateAsync(
      CreateDoctorDto createDto,
      CancellationToken ct = default)
        {
            // 1. Check if Clinic exists
            var clinic = await clinicRepository.GetByIdAsync(
                createDto.ClinicId, ct);

            if (clinic is null)
                throw new NotFoundException(
                    "The specified clinic does not exist.");

            // 2. Get all doctors
            var doctors = await DoctorRepository.GetAllAsync(ct);

            // 3. Check duplicate Email
            if (doctors.Any(d =>
                d.Email.Equals(
                    createDto.Email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException(
                    "A doctor with this email already exists.");
            }

            // 4. Check duplicate Phone
            if (doctors.Any(d => d.Phone == createDto.Phone))
            {
                throw new ConflictException(
                    "A doctor with this phone number already exists.");
            }

            // 5. Map DTO to Entity
            var doctor = mapper.Map<Doctor>(createDto);

            // 6. Save Doctor
            await DoctorRepository.AddAsync(doctor, ct);

            // 7. Return Doctor DTO
            return mapper.Map<DoctorDto>(doctor);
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
