namespace TopJobsAlert.Domain.Entities;

public class UserTrigger : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string CronExpression { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastRunAt { get; set; }
    public DateTime? NextRunAt { get; set; }

    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Filter> Filters { get; set; } = new List<Filter>();
    public ICollection<ScrapedJob> ScrapedJobs { get; set; } = new List<ScrapedJob>();
}
