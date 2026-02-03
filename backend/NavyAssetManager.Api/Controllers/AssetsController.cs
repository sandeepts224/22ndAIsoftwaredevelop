using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NavyAssetManager.Api.Data;
using NavyAssetManager.Api.DTOs;
using NavyAssetManager.Api.Models;

namespace NavyAssetManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AssetsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetDto>>> GetAssets(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int? locationId,
        [FromQuery] string? category)
    {
        var query = _context.Assets
            .Include(a => a.Location)
            .Include(a => a.AssignedUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            query = query.Where(a => 
                a.Name.ToLower().Contains(search) || 
                a.SerialNumber.ToLower().Contains(search));
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(a => a.Status == status);
        }

        if (locationId.HasValue)
        {
            query = query.Where(a => a.LocationId == locationId);
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(a => a.Category == category);
        }

        var assets = await query
            .OrderBy(a => a.Name)
            .Select(a => new AssetDto
            {
                Id = a.Id,
                Name = a.Name,
                SerialNumber = a.SerialNumber,
                Status = a.Status,
                LocationId = a.LocationId,
                LocationName = a.Location != null ? a.Location.Name : null,
                AssignedUserId = a.AssignedUserId,
                AssignedUserName = a.AssignedUser != null ? a.AssignedUser.FullName : null,
                Description = a.Description,
                Category = a.Category,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .ToListAsync();

        return Ok(assets);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AssetDto>> GetAsset(int id)
    {
        var asset = await _context.Assets
            .Include(a => a.Location)
            .Include(a => a.AssignedUser)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asset == null)
        {
            return NotFound();
        }

        return Ok(new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            SerialNumber = asset.SerialNumber,
            Status = asset.Status,
            LocationId = asset.LocationId,
            LocationName = asset.Location?.Name,
            AssignedUserId = asset.AssignedUserId,
            AssignedUserName = asset.AssignedUser?.FullName,
            Description = asset.Description,
            Category = asset.Category,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        });
    }

    [HttpGet("{id}/history")]
    public async Task<ActionResult<IEnumerable<StatusHistoryDto>>> GetAssetHistory(int id)
    {
        var history = await _context.StatusHistories
            .Include(sh => sh.ChangedByUser)
            .Where(sh => sh.AssetId == id)
            .OrderByDescending(sh => sh.ChangedDate)
            .Select(sh => new StatusHistoryDto
            {
                Id = sh.Id,
                AssetId = sh.AssetId,
                AssetName = sh.Asset.Name,
                OldStatus = sh.OldStatus,
                NewStatus = sh.NewStatus,
                ChangedDate = sh.ChangedDate,
                Notes = sh.Notes,
                ChangedByUserId = sh.ChangedByUserId,
                ChangedByUserName = sh.ChangedByUser != null ? sh.ChangedByUser.FullName : null
            })
            .ToListAsync();

        return Ok(history);
    }

    [HttpPost]
    public async Task<ActionResult<AssetDto>> CreateAsset(CreateAssetDto dto)
    {
        var existingAsset = await _context.Assets
            .FirstOrDefaultAsync(a => a.SerialNumber == dto.SerialNumber);

        if (existingAsset != null)
        {
            return BadRequest("An asset with this serial number already exists.");
        }

        var asset = new Asset
        {
            Name = dto.Name,
            SerialNumber = dto.SerialNumber,
            Status = dto.Status,
            LocationId = dto.LocationId,
            AssignedUserId = dto.AssignedUserId,
            Description = dto.Description,
            Category = dto.Category,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        await _context.Entry(asset).Reference(a => a.Location).LoadAsync();
        await _context.Entry(asset).Reference(a => a.AssignedUser).LoadAsync();

        return CreatedAtAction(nameof(GetAsset), new { id = asset.Id }, new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            SerialNumber = asset.SerialNumber,
            Status = asset.Status,
            LocationId = asset.LocationId,
            LocationName = asset.Location?.Name,
            AssignedUserId = asset.AssignedUserId,
            AssignedUserName = asset.AssignedUser?.FullName,
            Description = asset.Description,
            Category = asset.Category,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AssetDto>> UpdateAsset(int id, UpdateAssetDto dto)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset == null)
        {
            return NotFound();
        }

        var existingAsset = await _context.Assets
            .FirstOrDefaultAsync(a => a.SerialNumber == dto.SerialNumber && a.Id != id);

        if (existingAsset != null)
        {
            return BadRequest("An asset with this serial number already exists.");
        }

        var oldStatus = asset.Status;

        asset.Name = dto.Name;
        asset.SerialNumber = dto.SerialNumber;
        asset.Status = dto.Status;
        asset.LocationId = dto.LocationId;
        asset.AssignedUserId = dto.AssignedUserId;
        asset.Description = dto.Description;
        asset.Category = dto.Category;
        asset.UpdatedAt = DateTime.UtcNow;

        if (oldStatus != dto.Status)
        {
            var statusHistory = new StatusHistory
            {
                AssetId = asset.Id,
                OldStatus = oldStatus,
                NewStatus = dto.Status,
                ChangedDate = DateTime.UtcNow
            };
            _context.StatusHistories.Add(statusHistory);
        }

        await _context.SaveChangesAsync();

        await _context.Entry(asset).Reference(a => a.Location).LoadAsync();
        await _context.Entry(asset).Reference(a => a.AssignedUser).LoadAsync();

        return Ok(new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            SerialNumber = asset.SerialNumber,
            Status = asset.Status,
            LocationId = asset.LocationId,
            LocationName = asset.Location?.Name,
            AssignedUserId = asset.AssignedUserId,
            AssignedUserName = asset.AssignedUser?.FullName,
            Description = asset.Description,
            Category = asset.Category,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset == null)
        {
            return NotFound();
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        var categories = await _context.Assets
            .Where(a => a.Category != null)
            .Select(a => a.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return Ok(categories);
    }
}
