using System.ComponentModel.DataAnnotations;

namespace Madtorio.Data.Models;

public class ModRequestVote
{
    public int Id { get; set; }

    public int ModRequestId { get; set; }

    [StringLength(100)]
    public string? Username { get; set; }

    [Required]
    [StringLength(45)]
    public string IpAddress { get; set; } = string.Empty;

    public DateTime VotedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ModRequest? ModRequest { get; set; }
}
