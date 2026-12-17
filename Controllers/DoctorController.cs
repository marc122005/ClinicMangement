using ClinicManagementSystem.DTOs.Doctor;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Services.Classes;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangementSystem.Controllers
{
    public class DoctorController(DoctorService doctorService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
        {

            var result = await doctorService.GetAllClinicsAsync(ct);
            return Ok(result);

        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Doctor>> GetById(int id, CancellationToken ct = default)
        {

            var result = await doctorService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);

        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new { id = result.Id }, result);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
