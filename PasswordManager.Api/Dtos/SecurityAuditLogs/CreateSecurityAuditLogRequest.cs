namespace PasswordManager.Api.Dtos.SecurityAuditLogs;

public record CreateSecurityAuditLogRequest(
    Guid? UserId,
    Guid? VaultItemId,
    string Action,
    string? Details
);
