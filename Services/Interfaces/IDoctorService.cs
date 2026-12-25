using ClinicSystem.Dtos.Doctor;
using ClinicSystem.Dtos.Patient;

namespace ClinicSystem.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto> GetByIdAsync(int Id, CancellationToken ct = default);
        Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int Id, UpdateDoctorDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int Id, CancellationToken ct = default);
    }
}
