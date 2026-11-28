namespace StudyRoomBooking.Api.DTOs;

public class MessageDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int BookingId { get; set; }

    public string CreatedBy { get; set; } = string.Empty;
}