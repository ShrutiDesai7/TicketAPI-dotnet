using System.ComponentModel.DataAnnotations;

namespace TicketAPI.Models;

public sealed class AddCommentRequest
{
    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
}

