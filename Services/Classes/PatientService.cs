using AutoMapper;
using ClinicSystem.Dtos.Patient;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositorys.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class PatientService 
            (IGenaricRepository<Patient,int> patientRepository ,IMapper mapper): IPatientService
    {


        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
           var patient= await patientRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<PatientDto>>(patient);
        }

        public async Task<PatientDto> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdAsync(Id,ct);
            return mapper.Map<PatientDto>(patient);
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await patientRepository.AnyAsync(p => p.Phone == dto.Phone)) 
                    throw new ConflictException($"This Phone:{dto.Phone} is already exist");
            var patient = mapper.Map<Patient>(dto);
            await patientRepository.AddAsync(patient);
            return mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int Id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdAsync(Id);
            if (patient is null)
                throw new NotFoundException($"not Found patient With id{Id}");

            if (await patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id!=Id))
                throw new ConflictException($"This Phone:{dto.Phone} is already exist");
            mapper.Map(dto,patient);
            return await patientRepository.UpdateAsync(patient, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int Id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdAsync(Id);
            if (patient is null)
                throw new NotFoundException($"not Found patient With id{Id}");
            return await patientRepository.DeleteAsync(patient, ct) > 0;
        }



    }
}
