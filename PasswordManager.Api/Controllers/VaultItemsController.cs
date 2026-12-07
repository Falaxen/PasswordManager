using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordManager.Core;

namespace PasswordManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VaultItemsController : ControllerBase
{
    private readonly AppDbContext _db;

    public VaultItemsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/vaultitems?tag=gry
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll([FromQuery] string? tag)
    {
        var query = _db.VaultItems
            .AsNoTracking()
            .Include(i => i.Vault)
            .Include(i => i.ItemTags)
                .ThenInclude(it => it.Tag)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var normalized = tag.Trim().ToLowerInvariant();
            query = query.Where(i => i.ItemTags.Any(it => it.Tag.Name.ToLower() == normalized));
        }

        var items = await query
            .OrderByDescending(i => i.UpdatedAt)
            .Select(i => new
            {
                i.Id,
                i.Title,
                i.AppUrl,
                i.Username,
                i.Email,
                i.IsCompromised,
                i.UpdatedAt,
                VaultName = i.Vault.Name,
                Tags = i.ItemTags.Select(it => it.Tag.Name).ToList()
            })
            .ToListAsync();

        return Ok(items);
    }

    // POST: api/vaultitems
    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] CreateVaultItemRequest request)
    {
        var vaultExists = await _db.Vaults.AnyAsync(v => v.Id == request.VaultId);
        if (!vaultExists)
        {
            return BadRequest($"Sejf o Id={request.VaultId} nie istnieje.");
        }

        var item = new VaultItem
        {
            Id = Guid.NewGuid(),
            VaultId = request.VaultId,
            Title = request.Title.Trim(),
            AppUrl = request.AppUrl,
            Username = request.Username,
            Email = request.Email,
            EncryptedPassword = request.EncryptedPassword,
            CustomFieldsJson = request.CustomFieldsJson ?? "{}",
            UpdatedAt = DateTime.UtcNow
        };

        var distinctTags = (request.Tags ?? [])
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        foreach (var tagName in distinctTags)
        {
            var existingTag = await _db.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == tagName);
            if (existingTag is null)
            {
                existingTag = new Tag
                {
                    Id = Guid.NewGuid(),
                    Name = tagName
                };
                _db.Tags.Add(existingTag);
            }

            item.ItemTags.Add(new ItemTag
            {
                VaultItem = item,
                Tag = existingTag
            });
        }

        _db.VaultItems.Add(item);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = item.Id }, new
        {
            item.Id,
            item.Title,
            VaultId = item.VaultId,
            Tags = distinctTags
        });
    }
}

public record CreateVaultItemRequest(
    Guid VaultId,
    string Title,
    string? AppUrl,
    string? Username,
    string? Email,
    string EncryptedPassword,
    string? CustomFieldsJson,
    List<string>? Tags
);