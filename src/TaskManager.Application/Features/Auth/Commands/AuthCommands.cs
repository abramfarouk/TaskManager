using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.DTOs.Auth;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Auth.Commands;

#region Rigister
public record RegisterCommand(string FullName, string Email, string Password)
    : IRequest<ApiResponse<RegisterResponse>>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<RegisterResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public RegisterCommandHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var emailExists = await _userRepository.ExistsAsync(u => u.Email == request.Email.ToLower(), cancellationToken);
        if (emailExists)
            throw new ConflictException($"An account with email '{request.Email}' already exists.");
        var nameExists = await _userRepository.ExistsAsync(u => u.FullName == request.FullName, cancellationToken);
        if (nameExists)
            throw new ConflictException($"An account with name '{request.FullName}' already exists.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);

        var response = new RegisterResponse(user.FullName);
        return ApiResponse<RegisterResponse>.Created(response, "Account registered successfully.");
    }
}

#endregion 


#region Login
public record LoginCommand(string Email, string Password)
    : IRequest<ApiResponse<AuthResponse>>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<AuthResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.ToLower(), cancellationToken)
            ?? throw new UnauthorizedException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        var token = _jwtService.GenerateToken(user);
        var response = new AuthResponse(token, user.FullName, user.Email, user.Role, _jwtService.GetExpiration());

        return ApiResponse<AuthResponse>.Ok(response, "Login successful.");
    }
}

#endregion  