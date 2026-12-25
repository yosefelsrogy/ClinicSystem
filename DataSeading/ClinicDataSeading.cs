using ClinicSystem.Contexts;
using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text.Json;

namespace ClinicSystem.DataSeading
{
    public class ClinicDataSeading
    {
        public static async Task SeadAsync(ClinicDbContext dbcontext, string FolderPath, CancellationToken ct = default)
        {
                if (!await dbcontext.Clinics.AnyAsync()) 
                {
                    var clinics = LoadFromJson<Clinic>(FolderPath, "clinics.json");
                    dbcontext.Clinics.AddRange(clinics);

                }
                if (!await dbcontext.Patients.AnyAsync()) 
                {
                    var patien = LoadFromJson<Patient>(FolderPath, "patients.json");
                    dbcontext.Patients.AddRange(patien);

                }
                if (!await dbcontext.Doctors.AnyAsync()) 
                {
                    var doctors = LoadFromJson<Doctor>(FolderPath, "doctors.json");
                    dbcontext.Doctors.AddRange(doctors);

                }


                if (dbcontext.ChangeTracker.HasChanges())
                {
                    await dbcontext.SaveChangesAsync(ct);
                    Console.WriteLine("Seeding Successed ya jooo");
                }
           
            
        }
        private static List<T> LoadFromJson<T>(string FolderPath,string FileName)
        {
            var FullPath = Path.Combine(FolderPath, FileName);
            if (!File.Exists(FullPath))
                throw new FileNotFoundException();
            var option = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(FullPath),option) ?? [] ;
        }

    }
}
