using AutoMapper;
using ClinicSystem.Dtos.Doctor;
using ClinicSystem.Dtos.Patient;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositorys.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class DoctorService(IGenaricRepository<Doctor,int> doctorRepository,IMapper mapper) : IDoctorService
    {

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var d = await doctorRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(d);
        }

        public async Task<DoctorDto> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            var d = await doctorRepository.GetByIdAsync(Id, ct);
            return mapper.Map<DoctorDto>(d);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var d = mapper.Map<Doctor>(dto);
            await doctorRepository.AddAsync(d);
            return mapper.Map<DoctorDto>(d);
        }


        public async Task<bool> UpdateAsync(int Id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var d = await doctorRepository.GetByIdAsync(Id);
            if (d is null)
                throw new NotFoundException($"not Found Doctor With id{Id}");

            if (await doctorRepository.AnyAsync(p => p.Phone == dto.Phone))
                throw new ConflictException($"This Phone:{dto.Phone} is already exist");
            mapper.Map(dto,d);
            return await doctorRepository.UpdateAsync(d, ct) > 0;
        }


        public async Task<bool> DeleteAsync(int Id, CancellationToken ct = default)
        {
            var d = await doctorRepository.GetByIdAsync(Id);
            if (d is null)
                throw new NotFoundException($"not Found Doctor With id{Id}");
            return await doctorRepository.DeleteAsync(d, ct) > 0;
        }



    }
}
