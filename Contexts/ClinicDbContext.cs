using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicSystem.Contexts
{
    public class ClinicDbContext (DbContextOptions<ClinicDbContext> options) :DbContext(options) //primary ctor
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
       public DbSet<Clinic> Clinics { get; set; }
       public DbSet<Patient> Patients { get; set; }
       public DbSet<Doctor> Doctors { get; set; }

    }
}
