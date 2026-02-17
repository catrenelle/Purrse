namespace Purrse.Core.DTOs;

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Username, string Password);
public record AuthResponse(string Token, string RefreshToken, DateTime ExpiresAt, string Username, string? DisplayName);
public record RefreshRequest(string RefreshToken);

public record UserProfileResponse(
    string Username,
    string? DisplayName,
    string Email,
    DateTime CreatedAt,
    DateTime? LastLoginAt);

public record UpdateProfileRequest(string? DisplayName, string? Email);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
