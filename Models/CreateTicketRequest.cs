using System.ComponentModel.DataAnnotations;

namespace TicketAPI.Models;

public sealed class CreateTicketRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}

