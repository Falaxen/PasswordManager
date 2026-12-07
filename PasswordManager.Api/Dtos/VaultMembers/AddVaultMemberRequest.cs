using PasswordManager.Core;

namespace PasswordManager.Api.Dtos.VaultMembers;

public record AddVaultMemberRequest(
    Guid VaultId,
    Guid UserId,
    VaultRole Role
);
