using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Filters;
using Services.Interfaces;
using Services.Modals;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AuditTrailApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _service;
        public AuditController(IAuditService service) { _service = service; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuditCreateRequest req)
        {
            if (req == null) return BadRequest("Invalid payload");
            if (string.IsNullOrWhiteSpace(req.EntityName)) return BadRequest("EntityName is required");

            // Extract user id from JWT claims. Prefer 'sub' then NameIdentifier
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized("UserId claim not found in token");

            var result = await _service.CreateAuditAsync(req.Action, userId, req.EntityName, req.Before, req.After);
            return CreatedAtAction(nameof(GetRecent), new { id = result.Id }, result);
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecent([FromQuery] CommonFilter filter)
        {
            var list = await _service.GetRecentAsync(filter);
            return Ok(list);
        }
    }
}
