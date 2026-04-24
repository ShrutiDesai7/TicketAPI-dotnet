using System.ComponentModel.DataAnnotations;

namespace TicketAPI.Models;

public sealed class UpdateTicketStatusRequest
{
    [Required]
    public TicketStatus Status { get; set; }
}

