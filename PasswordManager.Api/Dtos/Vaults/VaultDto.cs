namespace PasswordManager.Api.Dtos.Vaults;

public record VaultDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt
);
