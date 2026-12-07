namespace PasswordManager.Api.Dtos.VaultItems;

public record UpdateVaultItemRequest(
    string Title,
    string? AppUrl,
    string? Username,
    string? Email,
    string? FaviconUrl,
    string? CustomFieldsJson,
    List<string>? Tags
);
