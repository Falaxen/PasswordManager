namespace PasswordManager.Api.Dtos.PasswordHistories;

public record PasswordHistoryDto(
    Guid Id,
    Guid VaultItemId,
    string OldEncryptedPassword,
    DateTime ChangedAt
);
