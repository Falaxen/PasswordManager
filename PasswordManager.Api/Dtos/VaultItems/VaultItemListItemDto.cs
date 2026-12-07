namespace PasswordManager.Api.Dtos.VaultItems;

public record VaultItemListItemDto(
    Guid Id,
    string Title,
    string? AppUrl,
    string? Username,
    string? Email,
    bool IsCompromised,
    DateTime UpdatedAt,
    string VaultName,
    List<string> Tags
);
