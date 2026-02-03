using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NavyAssetManager.Api.Models;

public class Asset
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Operational"; // Operational, Under Maintenance, Decommissioned

    public int? LocationId { get; set; }

    [ForeignKey("LocationId")]
    public Location? Location { get; set; }

    public int? AssignedUserId { get; set; }

    [ForeignKey("AssignedUserId")]
    public User? AssignedUser { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
