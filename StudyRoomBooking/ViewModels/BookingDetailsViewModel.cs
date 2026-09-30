namespace StudyRoomBooking.ViewModels;

public class BookingDetailsViewModel
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    // Room information, so the page can link back to the room
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string RoomLocation { get; set; } = string.Empty;
    public int RoomCapacity { get; set; }
}