namespace TaskManager.Application.DTOs.Auth;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password
);
public record RegisterResponse(
    string FullName
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string FullName,
    string Email,
    string Role,
    DateTime ExpiresAt
);
