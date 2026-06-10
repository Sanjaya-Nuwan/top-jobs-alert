namespace TopJobsAlert.Application.DTOs;

public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string FullName);

public record RefreshTokenRequest(string RefreshToken);
