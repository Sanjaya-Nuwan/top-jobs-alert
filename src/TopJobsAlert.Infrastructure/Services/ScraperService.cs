using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using TopJobsAlert.Application.Interfaces;

namespace TopJobsAlert.Infrastructure.Services;

public class ScraperService : IScraperService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ScraperService> _logger;
    private static readonly Random Random = new();

    private static readonly string[] UserAgents =
    [
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0",
        "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
    ];

    public ScraperService(IHttpClientFactory httpClientFactory, ILogger<ScraperService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ScrapedJobDto>> ScrapeJobsAsync(
        IEnumerable<string> categorySlugs,
        IEnumerable<string> filterSlugs,
        CancellationToken ct = default)
    {
        var allJobs = new List<ScrapedJobDto>();

        foreach (var slug in categorySlugs)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                var jobs = await ScrapeCategoryAsync(slug, ct);
                allJobs.AddRange(jobs);

                // Rate limiting: 5-10 second random delay
                var delay = Random.Next(5000, 10000);
                await Task.Delay(delay, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scraping category {Slug}", slug);
            }
        }

        return allJobs;
    }

    private async Task<List<ScrapedJobDto>> ScrapeCategoryAsync(string categorySlug, CancellationToken ct)
    {
        var url = $"https://www.topjobs.lk/applicant/vacancybyfunctionalarea.jsp?FA={categorySlug}";
        var client = _httpClientFactory.CreateClient("Scraper");
        client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgents[Random.Next(UserAgents.Length)]);

        var html = await client.GetStringAsync(url, ct);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var jobs = new List<ScrapedJobDto>();

        // Parse job listings from the page
        // TopJobs uses JavaScript openSizeWindow calls for job links
        var links = doc.DocumentNode.SelectNodes("//a[contains(@href, 'JobAdvertismentServlet')]");
        if (links == null) return jobs;

        foreach (var link in links)
        {
            var jobTitle = link.InnerText?.Trim();
            var href = link.GetAttributeValue("href", "");

            if (string.IsNullOrWhiteSpace(jobTitle) || string.IsNullOrWhiteSpace(href))
                continue;

            // Extract job URL from JavaScript call
            var jobUrl = ExtractJobUrl(href);
            var company = ExtractCompany(jobTitle);
            var title = ExtractTitle(jobTitle);

            if (!string.IsNullOrWhiteSpace(title))
            {
                jobs.Add(new ScrapedJobDto(title, company, jobUrl, null));
            }
        }

        _logger.LogInformation("Scraped {Count} jobs from category {Slug}", jobs.Count, categorySlug);
        return jobs;
    }

    private static string ExtractJobUrl(string href)
    {
        // href format: javascript:openSizeWindow('employer/JobAdvertismentServlet?ac=...&pg=index.jsp',...)
        var start = href.IndexOf('\'') + 1;
        var end = href.IndexOf('\'', start);
        if (start > 0 && end > start)
        {
            var path = href[start..end];
            return $"https://www.topjobs.lk/{path}";
        }
        return href;
    }

    private static string ExtractCompany(string text)
    {
        // Job listings often have format "Job Title Company Name"
        // The company is typically the last part after the job title
        var parts = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? parts[^1].Trim() : "Unknown";
    }

    private static string ExtractTitle(string text)
    {
        var parts = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0].Trim() : text.Trim();
    }
}
