using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Models;

public class Message
{
    public int Id { get; set; }

    [Required]
    [StringLength(440)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public int BookingId { get; set; }
}