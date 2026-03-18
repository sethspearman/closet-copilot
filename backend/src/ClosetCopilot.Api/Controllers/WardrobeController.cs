using System.Security.Claims;
using ClosetCopilot.Core.DTOs.Wardrobe;
using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WardrobeController : ControllerBase
{
    private readonly IWardrobeRepository _wardrobe;

    public WardrobeController(IWardrobeRepository wardrobe)
    {
        _wardrobe = wardrobe;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _wardrobe.GetByUserIdAsync(UserId());
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _wardrobe.GetByIdAsync(id, UserId());
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWardrobeItemRequest request)
    {
        var item = new WardrobeItem
        {
            UserId = UserId(),
            Name = request.Name,
            Category = request.Category,
            Subcategory = request.Subcategory,
            Color = request.Color,
            SecondaryColor = request.SecondaryColor,
            Pattern = request.Pattern,
            Season = request.Season,
            FormalityLevel = request.FormalityLevel,
            Brand = request.Brand,
            Notes = request.Notes,
            FitNotes = request.FitNotes,
        };

        var id = await _wardrobe.CreateAsync(item);
        item.Id = id;
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateWardrobeItemRequest request)
    {
        var existing = await _wardrobe.GetByIdAsync(id, UserId());
        if (existing is null) return NotFound();

        existing.Name = request.Name;
        existing.Category = request.Category;
        existing.Subcategory = request.Subcategory;
        existing.Color = request.Color;
        existing.SecondaryColor = request.SecondaryColor;
        existing.Pattern = request.Pattern;
        existing.Season = request.Season;
        existing.FormalityLevel = request.FormalityLevel;
        existing.Brand = request.Brand;
        existing.Notes = request.Notes;
        existing.FitNotes = request.FitNotes;

        await _wardrobe.UpdateAsync(existing);
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _wardrobe.GetByIdAsync(id, UserId());
        if (existing is null) return NotFound();

        await _wardrobe.DeleteAsync(id, UserId());
        return NoContent();
    }

    private int UserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
