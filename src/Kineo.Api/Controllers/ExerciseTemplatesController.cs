using System.Security.Claims;
using Kineo.Application.Authorization;
using Kineo.Application.DTOs.Exercises;
using Kineo.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kineo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Practitioner)]
public sealed class ExerciseTemplatesController : ControllerBase
{
    private readonly IExerciseTemplateService _templates;

    public ExerciseTemplatesController(IExerciseTemplateService templates) => _templates = templates;

    [HttpGet("mine")]
    [ProducesResponseType(typeof(IReadOnlyList<ExerciseTemplateDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExerciseTemplateDto>>> GetMine(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var items = await _templates.ListMineAsync(userId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExerciseTemplateDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ExerciseTemplateDto>> Create([FromBody] CreateExerciseTemplateRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var created = await _templates.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetMine), new { id = created.Id }, created);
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
