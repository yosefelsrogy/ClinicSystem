

using ClinicSystem.Dtos.Clinic;
using ClinicSystem.Dtos.Patient;

namespace ClinicSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct=default);
        Task<PatientDto> GetByIdAsync(int Id,CancellationToken ct=default);
        Task<PatientDto> CreateAsync(CreatePatientDto dto,CancellationToken ct=default);
        Task<bool> UpdateAsync(int Id,UpdatePatientDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int Id, CancellationToken ct = default);
    }
}
