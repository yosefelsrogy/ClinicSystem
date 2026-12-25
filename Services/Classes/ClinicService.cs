using AutoMapper;
using ClinicSystem.Dtos.Clinic;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositorys.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService    //ctor
        (IGenaricRepository<Clinic,int> clinicRepository,IMapper mapper) : IClinicService
    {  
        
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
           var clinics = await clinicRepository.GetAllAsync(ct);

            //mapping
           return mapper.Map<IEnumerable<ClinicDto>>(clinics);

        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinics = await clinicRepository.GetByIdAsync(id,ct);

            //mapping
            return mapper.Map<ClinicDto>(clinics);
        }

        public async Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await clinicRepository.AnyAsync(Z => Z.Name == dto.Name, ct))
                throw new ConflictException($" Clinic with Name: {dto.Name} is already Exist change name");
          var clinic = mapper.Map<Clinic>(dto);
            await clinicRepository.AddAsync(clinic);
            return mapper.Map<ClinicDto>(clinic);

        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) throw new NotFoundException("not Found this clinic");

            if (await clinicRepository.AnyAsync(z => z.Name == dto.Name && z.Id!=id, ct))
                throw new ConflictException($" Clinic with Name: {dto.Name} is already Exist change name");

            mapper.Map(dto,clinic);
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) throw new NotFoundException("not Found this clinic");
            return await clinicRepository.DeleteAsync(clinic) > 0; 
        }

        public async Task<bool> ChangeStatusAsync(int id, StatusClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.ISActive = dto.ISActive;
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }

    }
}
