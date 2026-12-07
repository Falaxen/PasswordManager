namespace PasswordManager.Api.Dtos.SecurityAuditLogs;

public record SecurityAuditLogDto(
    Guid Id,
    Guid? UserId,
    Guid? VaultItemId,
    string Action,
    string? Details,
    DateTime Timestamp
);
