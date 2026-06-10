namespace TopJobsAlert.Application.DTOs;

public record TriggerDto(
    Guid Id,
    string Name,
    string CronExpression,
    bool IsActive,
    DateTime? LastRunAt,
    DateTime? NextRunAt,
    List<CategoryDto> Categories,
    List<FilterDto> Filters);

public record CreateTriggerRequest(
    string Name,
    List<int> CategoryIds,
    List<int> FilterIds,
    string Frequency); // "every6hours", "every12hours", "daily"

public record UpdateTriggerRequest(
    string Name,
    List<int> CategoryIds,
    List<int> FilterIds,
    string Frequency,
    bool IsActive);

public record CategoryDto(int Id, string Name, string Slug);

public record FilterDto(int Id, string Name, string Slug);

public record ScrapedJobResponseDto(
    Guid Id,
    string JobTitle,
    string Company,
    string JobUrl,
    string? ClosingDate,
    DateTime ScrapedAt,
    bool EmailSent);
