using Microsoft.AspNetCore.Mvc;
using PatientClaims.API.DTOs;
using PatientClaims.API.Services;

namespace PatientClaims.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service) => _service = service;

        // GET api/patients?search=john&isActive=true&page=1&pageSize=20
        [HttpGet]
        public async Task<ActionResult<PagedResult<PatientListDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;
            return Ok(await _service.GetAllAsync(search, isActive, page, pageSize));
        }

        // GET api/patients/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PatientDto>> GetById(Guid id)
        {
            var patient = await _service.GetByIdAsync(id);
            return patient == null ? NotFound() : Ok(patient);
        }

        // POST api/patients
        [HttpPost]
        public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = User.Identity?.Name ?? "api-user";
            var created = await _service.CreateAsync(dto, currentUser);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT api/patients/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PatientDto>> Update(Guid id, [FromBody] UpdatePatientDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = User.Identity?.Name ?? "api-user";
            var updated = await _service.UpdateAsync(id, dto, currentUser);
            return updated == null ? NotFound() : Ok(updated);
        }

        // DELETE api/patients/{id}  (soft delete)
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
