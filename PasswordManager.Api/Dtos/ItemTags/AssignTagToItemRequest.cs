namespace PasswordManager.Api.Dtos.ItemTags;

public record AssignTagToItemRequest(
    Guid VaultItemId,
    string TagName
);
