namespace TopJobsAlert.Application.DTOs;

public record UserProfileDto(Guid Id, string Email, string FullName, bool IsEmailVerified);

public record UpdateProfileRequest(string FullName);
