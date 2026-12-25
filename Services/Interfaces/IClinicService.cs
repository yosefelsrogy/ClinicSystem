using ClinicSystem.Dtos.Clinic;
using ClinicSystem.Entities;

namespace ClinicSystem.Services.Interfaces
{
    public interface IClinicService
    {
       public Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
       public Task<ClinicDto?> GetByIdAsync(int id,CancellationToken ct = default);
        public Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default);
        public Task<bool> UpdateAsync(int id,UpdateClinicDto dto, CancellationToken ct = default);
        public Task<bool> ChangeStatusAsync(int id,StatusClinicDto dto, CancellationToken ct = default);
        public Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    }
}
