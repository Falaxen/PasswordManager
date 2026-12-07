namespace PasswordManager.Api.Dtos.Users;

public record LoginResponse(
    Guid UserId,
    string Email,
    string AccessToken
);
