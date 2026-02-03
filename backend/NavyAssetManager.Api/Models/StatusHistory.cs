using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NavyAssetManager.Api.Models;

public class StatusHistory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AssetId { get; set; }

    [ForeignKey("AssetId")]
    public Asset Asset { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string OldStatus { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string NewStatus { get; set; } = string.Empty;

    public DateTime ChangedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int? ChangedByUserId { get; set; }

    [ForeignKey("ChangedByUserId")]
    public User? ChangedByUser { get; set; }
}
