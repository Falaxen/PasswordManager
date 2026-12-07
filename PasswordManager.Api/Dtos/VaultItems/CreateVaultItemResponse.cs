namespace PasswordManager.Api.Dtos.VaultItems;

public record CreateVaultItemResponse(
    Guid Id,
    string Title,
    Guid VaultId,
    List<string> Tags
);
