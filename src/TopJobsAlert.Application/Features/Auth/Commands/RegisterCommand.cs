using MediatR;
using TopJobsAlert.Application.DTOs;

namespace TopJobsAlert.Application.Features.Auth.Commands;

public record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResponse>;
