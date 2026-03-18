using ClosetCopilot.Api.Contracts.Wardrobe;
using ClosetCopilot.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WardrobeController : ControllerBase
{
    private readonly WardrobeStore _wardrobeStore;

    public WardrobeController(WardrobeStore wardrobeStore)
    {
        _wardrobeStore = wardrobeStore;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WardrobeItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WardrobeItemDto>>> Get(CancellationToken cancellationToken)
    {
        var items = await _wardrobeStore.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WardrobeItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WardrobeItemDto>> Post(
        [FromBody] WardrobeItemCreateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Category) ||
            string.IsNullOrWhiteSpace(request.Subcategory) ||
            string.IsNullOrWhiteSpace(request.Color) ||
            string.IsNullOrWhiteSpace(request.Season) ||
            string.IsNullOrWhiteSpace(request.FormalityLevel))
        {
            return BadRequest(new
            {
                error = "All wardrobe fields are required for this MVP endpoint.",
            });
        }

        var item = await _wardrobeStore.CreateAsync(request, cancellationToken);

        return Created($"/api/wardrobe/{item.Id}", item);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deleted = await _wardrobeStore.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
