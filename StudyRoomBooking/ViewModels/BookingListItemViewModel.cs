namespace StudyRoomBooking.ViewModels;

// One booking in the Bookings list. Includes the room name, since the list
// shows bookings across all rooms.
public class BookingListItemViewModel
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}