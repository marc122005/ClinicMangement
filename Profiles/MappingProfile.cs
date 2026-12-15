using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;

namespace ClinicMangementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>().ReverseMap();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<UpdateClinicStatusDto, Clinic>();
        }
    }
}
