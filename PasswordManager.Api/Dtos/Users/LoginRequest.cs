namespace PasswordManager.Api.Dtos.Users;

public record LoginRequest(
    string Email,
    string MasterPassword
);
