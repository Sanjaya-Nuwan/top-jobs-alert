using TopJobsAlert.Application.Interfaces;
using TopJobsAlert.Domain.Interfaces;
using TopJobsAlert.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace TopJobsAlert.Infrastructure.Services;

public class TriggerProcessor
{
    private readonly ITriggerRepository _triggerRepository;
    private readonly IScraperService _scraperService;
    private readonly IEmailService _emailService;
    private readonly ILogger<TriggerProcessor> _logger;

    public TriggerProcessor(
        ITriggerRepository triggerRepository,
        IScraperService scraperService,
        IEmailService emailService,
        ILogger<TriggerProcessor> logger)
    {
        _triggerRepository = triggerRepository;
        _scraperService = scraperService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task ProcessTrigger(Guid triggerId)
    {
        try
        {
            var trigger = await _triggerRepository.GetByIdAsync(triggerId);
            if (trigger == null)
            {
                _logger.LogWarning("Trigger {TriggerId} not found", triggerId);
                return;
            }

            if (!trigger.IsActive)
            {
                _logger.LogInformation("Trigger {TriggerId} is not active, skipping", triggerId);
                return;
            }

            var categorySlugs = trigger.Categories.Select(c => c.Slug);
            var filterSlugs = trigger.Filters.Select(f => f.Slug);

            var jobs = await _scraperService.ScrapeJobsAsync(categorySlugs, filterSlugs);

            if (jobs != null && jobs.Count > 0)
            {
                try
                {
                    await _emailService.SendJobAlertEmailAsync(trigger.User.Email, trigger.User.FullName, trigger.Name, jobs);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed sending email for trigger {TriggerId}", triggerId);
                }
            }

            trigger.LastRunAt = DateTime.UtcNow;
            // NextRunAt is managed by scheduler (Hangfire). We update timestamp info.
            await _triggerRepository.UpdateAsync(trigger);
            _logger.LogInformation("Processed trigger {TriggerId}, found {Count} jobs", triggerId, jobs?.Count ?? 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing trigger {TriggerId}", triggerId);
        }
    }
}
