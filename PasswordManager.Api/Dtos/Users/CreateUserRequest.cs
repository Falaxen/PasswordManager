namespace PasswordManager.Api.Dtos.Users;

public record CreateUserRequest(
    string Email,
    string MasterPassword
);
