using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopJobsAlert.Application.DTOs;
using TopJobsAlert.Domain.Entities;
using TopJobsAlert.Infrastructure.Data;

namespace TopJobsAlert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TriggersController : ControllerBase
{
    private readonly AppDbContext _context;

    public TriggersController(AppDbContext context) => _context = context;

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException());

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TriggerDto>>> GetAll()
    {
        var userId = GetUserId();
        var triggers = await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var result = triggers.Select(t => new TriggerDto(
            t.Id, t.Name, t.CronExpression, t.IsActive, t.LastRunAt, t.NextRunAt,
            t.Categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug)).ToList(),
            t.Filters.Select(f => new FilterDto(f.Id, f.Name, f.Slug)).ToList()
        )).ToList();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TriggerDto>> GetById(Guid id)
    {
        var userId = GetUserId();
        var trigger = await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (trigger == null) return NotFound();

        return Ok(new TriggerDto(
            trigger.Id, trigger.Name, trigger.CronExpression, trigger.IsActive,
            trigger.LastRunAt, trigger.NextRunAt,
            trigger.Categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug)).ToList(),
            trigger.Filters.Select(f => new FilterDto(f.Id, f.Name, f.Slug)).ToList()
        ));
    }

    [HttpPost]
    public async Task<ActionResult<TriggerDto>> Create([FromBody] CreateTriggerRequest request)
    {
        var userId = GetUserId();

        var categories = await _context.Categories
            .Where(c => request.CategoryIds.Contains(c.Id))
            .ToListAsync();

        var filters = await _context.Filters
            .Where(f => request.FilterIds.Contains(f.Id))
            .ToListAsync();

        var cronExpression = request.Frequency.ToLowerInvariant() switch
        {
            "every6hours" => "0 */6 * * *",
            "every12hours" => "0 */12 * * *",
            "daily" => "0 8 * * *",
            _ => "0 8 * * *"
        };

        var trigger = new UserTrigger
        {
            UserId = userId,
            Name = request.Name,
            CronExpression = cronExpression,
            Categories = categories,
            Filters = filters,
            IsActive = true
        };

        _context.UserTriggers.Add(trigger);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = trigger.Id }, new TriggerDto(
            trigger.Id, trigger.Name, trigger.CronExpression, trigger.IsActive,
            trigger.LastRunAt, trigger.NextRunAt,
            trigger.Categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug)).ToList(),
            trigger.Filters.Select(f => new FilterDto(f.Id, f.Name, f.Slug)).ToList()
        ));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TriggerDto>> Update(Guid id, [FromBody] UpdateTriggerRequest request)
    {
        var userId = GetUserId();
        var trigger = await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (trigger == null) return NotFound();

        var categories = await _context.Categories
            .Where(c => request.CategoryIds.Contains(c.Id))
            .ToListAsync();

        var filters = await _context.Filters
            .Where(f => request.FilterIds.Contains(f.Id))
            .ToListAsync();

        var cronExpression = request.Frequency.ToLowerInvariant() switch
        {
            "every6hours" => "0 */6 * * *",
            "every12hours" => "0 */12 * * *",
            "daily" => "0 8 * * *",
            _ => "0 8 * * *"
        };

        trigger.Name = request.Name;
        trigger.CronExpression = cronExpression;
        trigger.IsActive = request.IsActive;
        trigger.Categories.Clear();
        foreach (var c in categories) trigger.Categories.Add(c);
        trigger.Filters.Clear();
        foreach (var f in filters) trigger.Filters.Add(f);
        trigger.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new TriggerDto(
            trigger.Id, trigger.Name, trigger.CronExpression, trigger.IsActive,
            trigger.LastRunAt, trigger.NextRunAt,
            trigger.Categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug)).ToList(),
            trigger.Filters.Select(f => new FilterDto(f.Id, f.Name, f.Slug)).ToList()
        ));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        var trigger = await _context.UserTriggers
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (trigger == null) return NotFound();

        _context.UserTriggers.Remove(trigger);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var userId = GetUserId();
        var trigger = await _context.UserTriggers
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (trigger == null) return NotFound();

        trigger.IsActive = !trigger.IsActive;
        trigger.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { trigger.IsActive });
    }
}
