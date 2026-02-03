using System.ComponentModel.DataAnnotations;

namespace NavyAssetManager.Api.Models;

public class Location
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Building { get; set; }

    [MaxLength(50)]
    public string? Room { get; set; }

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
