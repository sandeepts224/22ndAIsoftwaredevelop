namespace NavyAssetManager.Api.DTOs;

public class LocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Room { get; set; }
    public int AssetCount { get; set; }
}

public class CreateLocationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Room { get; set; }
}

public class UpdateLocationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Room { get; set; }
}
