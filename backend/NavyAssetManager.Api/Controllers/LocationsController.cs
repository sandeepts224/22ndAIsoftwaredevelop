using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NavyAssetManager.Api.Data;
using NavyAssetManager.Api.DTOs;
using NavyAssetManager.Api.Models;

namespace NavyAssetManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LocationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationDto>>> GetLocations()
    {
        var locations = await _context.Locations
            .Include(l => l.Assets)
            .OrderBy(l => l.Name)
            .Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Building = l.Building,
                Room = l.Room,
                AssetCount = l.Assets.Count
            })
            .ToListAsync();

        return Ok(locations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationDto>> GetLocation(int id)
    {
        var location = await _context.Locations
            .Include(l => l.Assets)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (location == null)
        {
            return NotFound();
        }

        return Ok(new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Building = location.Building,
            Room = location.Room,
            AssetCount = location.Assets.Count
        });
    }

    [HttpPost]
    public async Task<ActionResult<LocationDto>> CreateLocation(CreateLocationDto dto)
    {
        var location = new Location
        {
            Name = dto.Name,
            Building = dto.Building,
            Room = dto.Room
        };

        _context.Locations.Add(location);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLocation), new { id = location.Id }, new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Building = location.Building,
            Room = location.Room,
            AssetCount = 0
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationDto>> UpdateLocation(int id, UpdateLocationDto dto)
    {
        var location = await _context.Locations
            .Include(l => l.Assets)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (location == null)
        {
            return NotFound();
        }

        location.Name = dto.Name;
        location.Building = dto.Building;
        location.Room = dto.Room;

        await _context.SaveChangesAsync();

        return Ok(new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Building = location.Building,
            Room = location.Room,
            AssetCount = location.Assets.Count
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLocation(int id)
    {
        var location = await _context.Locations.FindAsync(id);

        if (location == null)
        {
            return NotFound();
        }

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
