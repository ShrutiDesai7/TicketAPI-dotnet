using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TicketAPI.Models;

public sealed class Comment
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public Ticket? Ticket { get; set; }
}

