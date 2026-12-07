namespace PasswordManager.Api.Dtos.Vaults;

public record VaultDetailsDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    int MemberCount,
    int ItemCount
);
