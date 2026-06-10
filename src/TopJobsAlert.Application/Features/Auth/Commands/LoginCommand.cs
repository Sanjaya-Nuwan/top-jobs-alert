using MediatR;
using TopJobsAlert.Application.DTOs;

namespace TopJobsAlert.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
