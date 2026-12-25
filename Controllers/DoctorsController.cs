using ClinicSystem.Dtos.Doctor;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ClinicSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DoctorDto>> GetAll(CancellationToken ct =default)
        {
            var result = await doctorService.GetAllAsync(ct);
            return Ok(result);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDto>> GetById(int id,CancellationToken ct =default)
        {
            var result = await doctorService.GetByIdAsync(id, ct);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Ctrate(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new { result.Id }, result);
        }

        [HttpPut]
        public async Task<ActionResult> Update(int id,UpdateDoctorDto dto,CancellationToken ct=default)
        {
            var result = await doctorService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id,CancellationToken ct=default)
        {
            var result = await doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
