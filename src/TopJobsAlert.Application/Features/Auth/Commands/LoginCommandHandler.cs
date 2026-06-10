using MediatR;
using TopJobsAlert.Application.DTOs;
using TopJobsAlert.Application.Interfaces;
using TopJobsAlert.Domain.Entities;
using TopJobsAlert.Domain.Interfaces;

namespace TopJobsAlert.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant(), cancellationToken);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var refreshTokenValue = _tokenService.GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _userRepository.AddRefreshTokenAsync(refreshToken, cancellationToken);

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);

        return new AuthResponse(accessToken, refreshTokenValue, DateTime.UtcNow.AddMinutes(15));
    }
}
