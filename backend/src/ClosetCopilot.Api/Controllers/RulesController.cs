using System.Security.Claims;
using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RulesController : ControllerBase
{
    private readonly ICompatibilityRuleRepository _rules;

    public RulesController(ICompatibilityRuleRepository rules)
    {
        _rules = rules;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rules = await _rules.GetByUserIdAsync(UserId());
        return Ok(rules);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CompatibilityRule request)
    {
        request.UserId = UserId();
        request.CreatedByUserId = UserId();

        if (request.SourceItemId is null && string.IsNullOrWhiteSpace(request.SourceCategory))
            return BadRequest(new { message = "Either SourceItemId or SourceCategory is required." });

        if (request.TargetItemId is null && string.IsNullOrWhiteSpace(request.TargetCategory))
            return BadRequest(new { message = "Either TargetItemId or TargetCategory is required." });

        var validTypes = new[] { "works_with", "avoid_with", "best_with" };
        if (!validTypes.Contains(request.RuleType))
            return BadRequest(new { message = $"RuleType must be one of: {string.Join(", ", validTypes)}" });

        var id = await _rules.CreateAsync(request);
        request.Id = id;
        return Ok(request);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CompatibilityRule request)
    {
        var existing = await _rules.GetByIdAsync(id, UserId());
        if (existing is null) return NotFound();

        request.Id = id;
        request.UserId = UserId();
        await _rules.UpdateAsync(request);
        return Ok(request);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _rules.GetByIdAsync(id, UserId());
        if (existing is null) return NotFound();

        await _rules.DeleteAsync(id, UserId());
        return NoContent();
    }

    private int UserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
