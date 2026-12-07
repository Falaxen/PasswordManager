namespace PasswordManager.Api.Dtos.VaultItems;

public record VaultItemDetailsDto(
    Guid Id,
    Guid VaultId,
    string VaultName,
    string Title,
    string? AppUrl,
    string? Username,
    string? Email,
    string EncryptedPassword,
    string? FaviconUrl,
    bool IsCompromised,
    string? CustomFieldsJson,
    DateTime UpdatedAt,
    List<string> Tags
);
