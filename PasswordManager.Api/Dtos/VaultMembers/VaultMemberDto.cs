using PasswordManager.Core;

namespace PasswordManager.Api.Dtos.VaultMembers;

public record VaultMemberDto(
    Guid VaultId,
    Guid UserId,
    string? UserEmail,
    VaultRole Role
);
