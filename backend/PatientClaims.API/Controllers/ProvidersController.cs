using Microsoft.AspNetCore.Mvc;
using PatientClaims.API.DTOs;
using PatientClaims.API.Services;

namespace PatientClaims.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviderService _service;

        public ProvidersController(IProviderService service) => _service = service;

        // GET api/providers?search=smith&isActive=true&page=1&pageSize=20
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProviderListDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;
            return Ok(await _service.GetAllAsync(search, isActive, page, pageSize));
        }

        // GET api/providers/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProviderDto>> GetById(Guid id)
        {
            var provider = await _service.GetByIdAsync(id);
            return provider == null ? NotFound() : Ok(provider);
        }

        // POST api/providers
        [HttpPost]
        public async Task<ActionResult<ProviderDto>> Create([FromBody] CreateProviderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = User.Identity?.Name ?? "api-user";
            var created = await _service.CreateAsync(dto, currentUser);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT api/providers/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ProviderDto>> Update(Guid id, [FromBody] UpdateProviderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = User.Identity?.Name ?? "api-user";
            var updated = await _service.UpdateAsync(id, dto, currentUser);
            return updated == null ? NotFound() : Ok(updated);
        }

        // DELETE api/providers/{id}  (soft delete)
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
