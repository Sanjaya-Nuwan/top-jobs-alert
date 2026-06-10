using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopJobsAlert.Application.DTOs;
using TopJobsAlert.Infrastructure.Data;

namespace TopJobsAlert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug))
            .ToListAsync();

        return Ok(categories);
    }
}

[ApiController]
[Route("api/[controller]")]
public class FiltersController : ControllerBase
{
    private readonly AppDbContext _context;

    public FiltersController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FilterDto>>> GetAll()
    {
        var filters = await _context.Filters
            .Select(f => new FilterDto(f.Id, f.Name, f.Slug))
            .ToListAsync();

        return Ok(filters);
    }
}
