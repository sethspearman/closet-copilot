using System.Security.Claims;
using ClosetCopilot.Core.DTOs.Recommendations;
using ClosetCopilot.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _recommendations;

    public RecommendationsController(IRecommendationService recommendations)
    {
        _recommendations = recommendations;
    }

    [HttpPost]
    public async Task<IActionResult> Generate(RecommendationRequest request)
    {
        var result = await _recommendations.GenerateAsync(UserId(), request);
        return Ok(result);
    }

    private int UserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
