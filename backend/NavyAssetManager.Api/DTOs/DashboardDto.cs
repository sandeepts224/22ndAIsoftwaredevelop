namespace NavyAssetManager.Api.DTOs;

public class DashboardDto
{
    public int TotalAssets { get; set; }
    public int OperationalAssets { get; set; }
    public int UnderMaintenanceAssets { get; set; }
    public int DecommissionedAssets { get; set; }
    public List<CategoryCount> AssetsByCategory { get; set; } = new();
    public List<LocationCount> AssetsByLocation { get; set; } = new();
    public List<RecentActivity> RecentActivities { get; set; } = new();
}

public class CategoryCount
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class LocationCount
{
    public string Location { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RecentActivity
{
    public int Id { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}
