using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Api.DTOs;

public class CreateBookingDto
{
    [Required]
    [StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }
}
