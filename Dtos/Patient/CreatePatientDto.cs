using ClinicSystem.Entities.Enums;

namespace ClinicSystem.Dtos.Patient
{
    public class CreatePatientDto
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }
    }
}
