namespace PasswordManager.Api.Dtos.Vaults;

public record CreateVaultRequest(
    string Name,
    string? Description
);
