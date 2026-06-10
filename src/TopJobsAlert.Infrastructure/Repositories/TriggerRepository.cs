using Microsoft.EntityFrameworkCore;
using TopJobsAlert.Domain.Entities;
using TopJobsAlert.Domain.Interfaces;
using TopJobsAlert.Infrastructure.Data;

namespace TopJobsAlert.Infrastructure.Repositories;

public class TriggerRepository : ITriggerRepository
{
    private readonly AppDbContext _context;

    public TriggerRepository(AppDbContext context) => _context = context;

    public async Task<UserTrigger?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<UserTrigger>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<UserTrigger>> GetActiveTriggersAsync(CancellationToken ct = default)
        => await _context.UserTriggers
            .Include(t => t.Categories)
            .Include(t => t.Filters)
            .Include(t => t.User)
            .Where(t => t.IsActive)
            .ToListAsync(ct);

    public async Task<UserTrigger> AddAsync(UserTrigger trigger, CancellationToken ct = default)
    {
        _context.UserTriggers.Add(trigger);
        await _context.SaveChangesAsync(ct);
        return trigger;
    }

    public async Task UpdateAsync(UserTrigger trigger, CancellationToken ct = default)
    {
        trigger.UpdatedAt = DateTime.UtcNow;
        _context.UserTriggers.Update(trigger);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(UserTrigger trigger, CancellationToken ct = default)
    {
        _context.UserTriggers.Remove(trigger);
        await _context.SaveChangesAsync(ct);
    }
}
