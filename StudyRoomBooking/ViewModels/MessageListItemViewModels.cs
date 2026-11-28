namespace StudyRoomBooking.ViewModels;

// One message in the list on the booking page.
public class MessageListItemViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int BookingId { get; set; } // Used by the delete page to link back to the booking
    public string CreatedBy { get; set; } = string.Empty;
    // True when the logged-in user wrote the message. Decides if Edit/Delete is shown.
    public bool IsAuthor { get; set; }
}