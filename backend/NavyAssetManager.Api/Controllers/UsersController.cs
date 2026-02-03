using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NavyAssetManager.Api.Data;
using NavyAssetManager.Api.DTOs;
using NavyAssetManager.Api.Models;

namespace NavyAssetManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await _context.Users
            .Include(u => u.AssignedAssets)
            .OrderBy(u => u.FullName)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                Department = u.Department,
                CreatedAt = u.CreatedAt,
                AssignedAssetCount = u.AssignedAssets.Count
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _context.Users
            .Include(u => u.AssignedAssets)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Department = user.Department,
            CreatedAt = user.CreatedAt,
            AssignedAssetCount = user.AssignedAssets.Count
        });
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto dto)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username || u.Email == dto.Email);

        if (existingUser != null)
        {
            return BadRequest("A user with this username or email already exists.");
        }

        var user = new User
        {
            Username = dto.Username,
            Password = dto.Password,
            Email = dto.Email,
            FullName = dto.FullName,
            Department = dto.Department,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Department = user.Department,
            CreatedAt = user.CreatedAt,
            AssignedAssetCount = 0
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, UpdateUserDto dto)
    {
        var user = await _context.Users
            .Include(u => u.AssignedAssets)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => (u.Username == dto.Username || u.Email == dto.Email) && u.Id != id);

        if (existingUser != null)
        {
            return BadRequest("A user with this username or email already exists.");
        }

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.FullName = dto.FullName;
        user.Department = dto.Department;

        await _context.SaveChangesAsync();

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Department = user.Department,
            CreatedAt = user.CreatedAt,
            AssignedAssetCount = user.AssignedAssets.Count
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
