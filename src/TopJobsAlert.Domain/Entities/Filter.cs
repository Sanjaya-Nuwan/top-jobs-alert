namespace TopJobsAlert.Domain.Entities;

public class Filter
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public ICollection<UserTrigger> Triggers { get; set; } = new List<UserTrigger>();
}
