namespace PasswordManager.Api.Dtos.VaultItems;

public record CreateVaultItemRequest(
    Guid VaultId,
    string Title,
    string? AppUrl,
    string? Username,
    string? Email,
    string EncryptedPassword,
    string? CustomFieldsJson,
    List<string>? Tags
);
