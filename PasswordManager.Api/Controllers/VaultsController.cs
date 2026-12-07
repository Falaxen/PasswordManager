using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordManager.Api.Dtos.Vaults;
using PasswordManager.Core;

namespace PasswordManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VaultsController : ControllerBase
{
    private readonly AppDbContext _db;

    public VaultsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/vaults
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VaultDto>>> GetAll()
    {
        var vaults = await _db.Vaults
            .AsNoTracking()
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VaultDto(
                v.Id,
                v.Name,
                v.Description,
                v.CreatedAt
            ))
            .ToListAsync();

        return Ok(vaults);
    }

    // GET: api/vaults/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VaultDetailsDto>> GetById(Guid id)
    {
        var vault = await _db.Vaults
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VaultDetailsDto(
                v.Id,
                v.Name,
                v.Description,
                v.CreatedAt,
                v.Members.Count,
                v.Items.Count
            ))
            .FirstOrDefaultAsync();

        if (vault is null)
        {
            return NotFound($"Sejf o Id={id} nie istnieje.");
        }

        return Ok(vault);
    }

    // POST: api/vaults
    [HttpPost]
    public async Task<ActionResult<VaultDto>> Create([FromBody] CreateVaultRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Nazwa sejfu jest wymagana.");
        }

        var owner = await _db.Users.FirstOrDefaultAsync(u => u.Email == DevDefaults.DemoUserEmail);
        if (owner is null)
        {
            return BadRequest(
                $"Brak użytkownika demo ({DevDefaults.DemoUserEmail}). Uruchom API w Development — seed tworzy go przy starcie.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var vault = new Vault
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        _db.Vaults.Add(vault);
        _db.VaultMembers.Add(new VaultMember
        {
            Vault = vault,
            UserId = owner.Id,
            Role = VaultRole.Owner
        });

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        var response = new VaultDto(
            vault.Id,
            vault.Name,
            vault.Description,
            vault.CreatedAt
        );

        return CreatedAtAction(nameof(GetById), new { id = vault.Id }, response);
    }
}
