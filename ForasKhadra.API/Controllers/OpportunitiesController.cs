using ForasKhadra.API.Models;
using ForasKhadra.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ForasKhadra.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpportunitiesController : ControllerBase
    {
        private readonly IOpportunityService _service;

        public OpportunitiesController(IOpportunityService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
           [FromQuery] string? searchTerm,
           [FromQuery] string? type,
           [FromQuery] string? country,
           [FromQuery] bool? isFullyFunded,
           [FromQuery] int pageNumber = 1,
           [FromQuery] int pageSize = 10)
        {
            var opportunities = await _service.GetAllAsync(searchTerm, type, country, isFullyFunded, pageNumber, pageSize);
            return Ok(opportunities);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var opportunity = await _service.GetByIdAsync(id);

            if (opportunity == null)
                return NotFound();

            return Ok(opportunity);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Opportunity opportunity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdOpportunity = await _service.CreateAsync(opportunity);

            return CreatedAtAction(nameof(GetById), new { id = createdOpportunity.Id }, createdOpportunity);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Opportunity opportunity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isUpdated = await _service.UpdateAsync(id, opportunity);

            if (!isUpdated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _service.DeleteAsync(id);

            if (!isDeleted)
                return NotFound();

            return NoContent();
        }
    }
}