using ClinicSystem.Entities.Enums;

namespace ClinicSystem.Dtos.Doctor
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }

        public int ClinicId { get; set; }
        public string ClinicName { get; set; }
    }
}
