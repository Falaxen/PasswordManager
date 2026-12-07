namespace PasswordManager.Api.Dtos.Vaults;

public record UpdateVaultRequest(
    string Name,
    string? Description
);
