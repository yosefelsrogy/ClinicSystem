
using AutoMapper;
using ClinicSystem.Dtos.Clinic;
using ClinicSystem.Dtos.Doctor;
using ClinicSystem.Dtos.Patient;
using ClinicSystem.Entities;

namespace ClinicSystem.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
            PatientMapping();
            DoctorMapping();
        }

        private void ClinicMapping()
        {
            CreateMap<Clinic, ClinicDto>().ReverseMap();
            CreateMap<Clinic, CreateClinicDto>().ReverseMap();
            CreateMap<Clinic, UpdateClinicDto>().ReverseMap();
        }
        private void PatientMapping()
        {
            CreateMap<Patient, PatientDto>().ReverseMap();
            CreateMap<Patient, CreatePatientDto>().ReverseMap();
            CreateMap<Patient, UpdatePatientDto>().ReverseMap();

        }
        private void DoctorMapping()
        {
            CreateMap<Doctor, DoctorDto>()
                        .ForMember(m => m.ClinicName, o => o.MapFrom(s => s.clinic));
            CreateMap<DoctorDto, Doctor>();
                        
               
            CreateMap<Doctor, CreateDoctorDto>().ReverseMap();
            CreateMap<Doctor, UpdateDoctorDto>().ReverseMap();


        }
    }
}
