using ClinicSystem.Entities.Enums;

namespace ClinicSystem.Dtos.Patient
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DOB { get; set; }
        public string Gender { get; set; }
    }
}
