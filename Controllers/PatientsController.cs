using ClinicSystem.Dtos.Patient;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController(IPatientService patientService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PatientDto>> GetAll(CancellationToken ct = default)
        {
           var result = await patientService.GetAllAsync(ct);
            return Ok(result);
        }

      [HttpGet("{id:int}")]
      [ProducesResponseType(StatusCodes.Status200OK)]
      [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id,CancellationToken ct = default)
        {
           var result = await patientService.GetByIdAsync(id,ct);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto,CancellationToken ct = default)
        {
            var result = await patientService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new {result.Id},result);
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id,UpdatePatientDto dto,CancellationToken ct = default)
        {
            var result = await patientService.UpdateAsync(id,dto, ct);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id,CancellationToken ct = default)   
        {
            var result = await patientService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }   
}
