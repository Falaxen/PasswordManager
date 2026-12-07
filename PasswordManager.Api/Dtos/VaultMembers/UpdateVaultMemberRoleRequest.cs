using PasswordManager.Core;

namespace PasswordManager.Api.Dtos.VaultMembers;

public record UpdateVaultMemberRoleRequest(
    VaultRole Role
);
