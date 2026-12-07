namespace PasswordManager.Api.Dtos.ItemTags;

public record ItemTagDto(
    Guid VaultItemId,
    Guid TagId,
    string TagName
);
