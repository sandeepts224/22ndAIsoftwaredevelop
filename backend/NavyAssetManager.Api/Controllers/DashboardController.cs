using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NavyAssetManager.Api.Data;
using NavyAssetManager.Api.DTOs;

namespace NavyAssetManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var totalAssets = await _context.Assets.CountAsync();
        var operationalAssets = await _context.Assets.CountAsync(a => a.Status == "Operational");
        var underMaintenanceAssets = await _context.Assets.CountAsync(a => a.Status == "Under Maintenance");
        var decommissionedAssets = await _context.Assets.CountAsync(a => a.Status == "Decommissioned");

        var assetsByCategory = await _context.Assets
            .Where(a => a.Category != null)
            .GroupBy(a => a.Category!)
            .Select(g => new CategoryCount
            {
                Category = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(c => c.Count)
            .ToListAsync();

        var assetsByLocation = await _context.Locations
            .Select(l => new LocationCount
            {
                Location = l.Name,
                Count = l.Assets.Count
            })
            .OrderByDescending(c => c.Count)
            .ToListAsync();

        var recentActivities = await _context.StatusHistories
            .Include(sh => sh.Asset)
            .OrderByDescending(sh => sh.ChangedDate)
            .Take(10)
            .Select(sh => new RecentActivity
            {
                Id = sh.Id,
                AssetName = sh.Asset.Name,
                Action = $"Status changed from {sh.OldStatus} to {sh.NewStatus}",
                Date = sh.ChangedDate
            })
            .ToListAsync();

        return Ok(new DashboardDto
        {
            TotalAssets = totalAssets,
            OperationalAssets = operationalAssets,
            UnderMaintenanceAssets = underMaintenanceAssets,
            DecommissionedAssets = decommissionedAssets,
            AssetsByCategory = assetsByCategory,
            AssetsByLocation = assetsByLocation,
            RecentActivities = recentActivities
        });
    }
}
