using ClinicSystem;
using ClinicSystem.Contexts;
using ClinicSystem.Exceptions;
using ClinicSystem.Profiles;
using ClinicSystem.Repositorys.Classes;
using ClinicSystem.Repositorys.Interfaces;
using ClinicSystem.Services.Classes;
using ClinicSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ClinicDbContext>(c =>
{
    c.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});
builder.Services.AddScoped(typeof(IGenaricRepository<,>),typeof( GenaricRepo<,>));
builder.Services.AddAutoMapper(x =>
                {
                    x.AddProfile(new MappingProfile());
                });
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
var app = builder.Build();

//MidelWare
    
//Sead File
await app.MigrateAndSeedAsync();

app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
    
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
