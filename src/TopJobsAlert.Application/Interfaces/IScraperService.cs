namespace TopJobsAlert.Application.Interfaces;

public interface IScraperService
{
    Task<IReadOnlyList<ScrapedJobDto>> ScrapeJobsAsync(
        IEnumerable<string> categorySlugs,
        IEnumerable<string> filterSlugs,
        CancellationToken ct = default);
}

public record ScrapedJobDto(string JobTitle, string Company, string JobUrl, string? ClosingDate);
