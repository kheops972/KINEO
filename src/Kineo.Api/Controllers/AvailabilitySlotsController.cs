using System.Security.Claims;
using Kineo.Application.Authorization;
using Kineo.Application.DTOs.Availability;
using Kineo.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kineo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AvailabilitySlotsController : ControllerBase
{
    private readonly IAvailabilitySlotService _slots;

    public AvailabilitySlotsController(IAvailabilitySlotService slots) => _slots = slots;

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<AvailabilitySlotDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AvailabilitySlotDto>>> ListOpen([FromQuery] Guid practitionerProfileId, CancellationToken cancellationToken)
    {
        var items = await _slots.ListOpenAsync(practitionerProfileId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Practitioner)]
    [ProducesResponseType(typeof(AvailabilitySlotDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AvailabilitySlotDto>> Create([FromBody] CreateAvailabilitySlotRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var created = await _slots.CreateForPractitionerAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(ListOpen), new { practitionerProfileId = created.PractitionerProfileId }, created);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (sub is null || !Guid.TryParse(sub, out var id))
        {
            throw new InvalidOperationException("User id claim is missing.");
        }

        return id;
    }
}
