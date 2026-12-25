using ClinicSystem.Contexts;
using ClinicSystem.DataSeading;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app)
        {
            //Scope service
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();

             var Pending = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if(Pending.Count>0)
            {
                await dbcontext.Database.MigrateAsync();//UpdateDb
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "Files");//folder files Path

            await ClinicDataSeading.SeadAsync(dbcontext,folderPath);
            return app;
        }
    }
}
