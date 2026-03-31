using System.ComponentModel.DataAnnotations;

namespace Madtorio.Data.Models;

public class ModRequestLog
{
    public int Id { get; set; }

    [StringLength(100)]
    public string? Username { get; set; }

    [Required]
    [StringLength(45)]
    public string IpAddress { get; set; } = string.Empty;

    public int ModRequestId { get; set; }

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ModRequest? ModRequest { get; set; }
}
