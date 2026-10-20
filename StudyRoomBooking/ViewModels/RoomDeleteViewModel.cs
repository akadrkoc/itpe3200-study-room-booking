namespace StudyRoomBooking.ViewModels;

// Shown on the delete page.
// A room can only be deleted when none of its bookings are still active.
public class RoomDeleteViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    // Bookings that have not ended yet, including one that is going on now
    public int ActiveBookingCount { get; set; }

    public bool CanDelete => ActiveBookingCount == 0;
}