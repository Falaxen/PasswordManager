namespace PasswordManager.Api.Dtos.Users;

public record UserDto(
    Guid Id,
    string Email,
    DateTime CreatedAt
);
