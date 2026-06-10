namespace TopJobsAlert.Application.Interfaces;

public interface IEmailService
{
    Task SendJobAlertEmailAsync(string toEmail, string userName, string triggerName,
        IReadOnlyList<ScrapedJobDto> jobs, CancellationToken ct = default);
}
