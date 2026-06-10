using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using TopJobsAlert.Application.Interfaces;

namespace TopJobsAlert.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendJobAlertEmailAsync(string toEmail, string userName, string triggerName,
        IReadOnlyList<ScrapedJobDto> jobs, CancellationToken ct = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            _configuration["Email:FromName"] ?? "TopJobs Alert",
            _configuration["Email:FromAddress"] ?? "noreply@topjobsalert.com"));
        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = $"Job Alert: {triggerName} - {jobs.Count} new openings";

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = BuildHtmlEmail(userName, triggerName, jobs)
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(
            _configuration["Email:SmtpHost"] ?? "smtp.gmail.com",
            int.Parse(_configuration["Email:SmtpPort"] ?? "587"),
            SecureSocketOptions.StartTls, ct);

        await client.AuthenticateAsync(
            _configuration["Email:Username"],
            _configuration["Email:Password"], ct);

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);

        _logger.LogInformation("Sent job alert email to {Email} with {Count} jobs", toEmail, jobs.Count);
    }

    private static string BuildHtmlEmail(string userName, string triggerName, IReadOnlyList<ScrapedJobDto> jobs)
    {
        var rows = string.Join("", jobs.Select(j =>
            $"<tr><td><a href=\"{System.Net.WebUtility.HtmlEncode(j.JobUrl)}\">{System.Net.WebUtility.HtmlEncode(j.JobTitle)}</a></td>" +
            $"<td>{System.Net.WebUtility.HtmlEncode(j.Company)}</td>" +
            $"<td>{System.Net.WebUtility.HtmlEncode(j.ClosingDate ?? "N/A")}</td></tr>"));

        return $"""
            <html>
            <body style="font-family: Arial, sans-serif; max-width: 800px; margin: 0 auto;">
                <h2>Hi {System.Net.WebUtility.HtmlEncode(userName)},</h2>
                <p>Your job alert <strong>{System.Net.WebUtility.HtmlEncode(triggerName)}</strong> found <strong>{jobs.Count}</strong> new openings:</p>
                <table style="width: 100%; border-collapse: collapse; margin-top: 20px;">
                    <thead>
                        <tr style="background-color: #f4f4f4;">
                            <th style="padding: 10px; text-align: left; border: 1px solid #ddd;">Job Title</th>
                            <th style="padding: 10px; text-align: left; border: 1px solid #ddd;">Company</th>
                            <th style="padding: 10px; text-align: left; border: 1px solid #ddd;">Closing Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        {rows}
                    </tbody>
                </table>
                <p style="margin-top: 20px; color: #666;">This is an automated alert from TopJobs Alert System.</p>
            </body>
            </html>
            """;
    }
}
