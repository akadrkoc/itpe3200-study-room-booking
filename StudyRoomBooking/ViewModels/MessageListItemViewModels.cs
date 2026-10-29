namespace StudyRoomBooking.ViewModels;

// One message in the list on the booking page.
// The author is added when login is in place.
public class MessageListItemViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int BookingId { get; set; }// Used by the delete page to link back to the booking
}