using ClosetCopilot.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OccasionsController : ControllerBase
{
    private readonly IOccasionRepository _occasions;

    public OccasionsController(IOccasionRepository occasions)
    {
        _occasions = occasions;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var occasions = await _occasions.GetAllActiveAsync();
        return Ok(occasions);
    }
}
