namespace PasswordManager.Api.Dtos.VaultItems;

public record ChangeVaultItemPasswordRequest(
    string NewEncryptedPassword
);
