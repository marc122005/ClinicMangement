
using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicMangementSystem.DTOs.Patients;
using ClinicMangementSystem.Entities;

namespace ClinicMangementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // =========================
            // Clinic Mappings
            // =========================

            CreateMap<Clinic, ClinicDto>().ReverseMap();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<Clinic, CreateClinicDto>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<UpdateClinicStatusDto, Clinic>();


            // =========================
            // Doctor Mappings
            // =========================

            CreateMap<Doctor, DoctorDto>().ReverseMap();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<Doctor, CreateDoctorDto>();
            CreateMap<UpdateDoctorDto, Doctor>();
            CreateMap<Doctor, UpdateDoctorDto>();


            // =========================
            // Patient Mappings
            // =========================

            CreateMap<Patient, PatientDto>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.Age, o => o.MapFrom(s => CalculateAge(s.DateOfBirth)));
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }

        private static int CalculateAge(DateOnly dateOfBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth > today.AddYears(-age)) age--;
            return age;
        }
    }
}
