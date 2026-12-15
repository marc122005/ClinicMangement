using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
namespace ClinicMangementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicsController(IClinicService clinicService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
    {

        var result = await clinicService.GetAllClinicsAsync(ct);
        return Ok(result);

    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Clinic>> GetById(int id , CancellationToken ct = default)
    {

        var result = await clinicService.GetByIdAsync(id, ct);
        if (result is null) return NotFound();
        return Ok(result);
        
    }
}
