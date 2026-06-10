namespace TopJobsAlert.Domain.Entities;

public class ScrapedJob : BaseEntity
{
    public Guid TriggerId { get; set; }
    public UserTrigger Trigger { get; set; } = null!;
    public string JobTitle { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string JobUrl { get; set; } = string.Empty;
    public string? ClosingDate { get; set; }
    public DateTime ScrapedAt { get; set; } = DateTime.UtcNow;
    public bool EmailSent { get; set; }
    public DateTime? EmailSentAt { get; set; }
}
