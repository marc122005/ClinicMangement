using AutoMapper;
using ClinicMangementSystem.DTOs.Patients;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Exceptions;
using ClinicMangementSystem.Repositories.Inrerfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    // Errors are thrown as custom exceptions and turned into responses by GlobalExceptionHandler
    public class PatientService(
        IGenericRepository<Patient, int> patientRepository,
        IMapper mapper) : IPatientService
    {
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var patients = await patientRepository.GetAllAsync(cancellationToken);
            return mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var patient = await GetPatientOrThrowAsync(id, cancellationToken);
            return mapper.Map<PatientDto>(patient);
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto createDto, CancellationToken cancellationToken = default)
        {
            ValidateDateOfBirth(createDto.DateOfBirth!.Value);
            await EnsureUniqueAsync(null, createDto.Phone, createDto.Email, cancellationToken);

            var patient = mapper.Map<Patient>(createDto);
            await patientRepository.AddAsync(patient, cancellationToken);

            return mapper.Map<PatientDto>(patient);
        }

        public async Task UpdateAsync(int id, UpdatePatientDto updateDto, CancellationToken cancellationToken = default)
        {
            var patient = await GetPatientOrThrowAsync(id, cancellationToken);

            ValidateDateOfBirth(updateDto.DateOfBirth!.Value);
            await EnsureUniqueAsync(id, updateDto.Phone, updateDto.Email, cancellationToken);

            mapper.Map(updateDto, patient);
            await patientRepository.UpdateAsync(patient, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var patient = await GetPatientOrThrowAsync(id, cancellationToken);
            await patientRepository.DeleteAsync(patient, cancellationToken);
        }

        // ================= Helpers =================

        private async Task<Patient> GetPatientOrThrowAsync(int id, CancellationToken cancellationToken)
        {
            return await patientRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Patient with id: {id} was not found.");
        }

        private static void ValidateDateOfBirth(DateOnly dateOfBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (dateOfBirth > today)
                throw new BadRequestException("Date of birth cannot be in the future.");

            if (dateOfBirth < today.AddYears(-130))
                throw new BadRequestException("Date of birth is not valid.");
        }

        // excludeId = null on create, = the patient's own id on update (so it doesn't conflict with itself)
        private async Task EnsureUniqueAsync(int? excludeId, string phone, string? email, CancellationToken cancellationToken)
        {
            if (await patientRepository.AnyAsync(p => p.Phone == phone && p.Id != excludeId, cancellationToken))
                throw new ConflictException($"Patient with phone: {phone} already exists.");

            if (!string.IsNullOrWhiteSpace(email)
                && await patientRepository.AnyAsync(p => p.Email == email && p.Id != excludeId, cancellationToken))
                throw new ConflictException($"Patient with email: {email} already exists.");
        }
    }
}
