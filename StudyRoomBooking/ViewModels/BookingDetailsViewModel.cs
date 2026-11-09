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


    // Messages in the session, oldest first
    public List<MessageListItemViewModel> Messages { get; set; } = new();

    // Empty form for writing a new message in this session
    public MessageFormViewModel NewMessage { get; set; } = new();

    // PARTICIPATION
    // Everyone who has joined, including the person who booked.
    // The names are only shown to logged-in users, since they are email addresses.
    public List<string> Participants { get; set; } = new();
    public int ParticipantCount => Participants.Count;

    // The person who booked counts as a participant.
    public bool IsOwner { get; set; }
    public bool IsParticipating { get; set; }
    public bool HasEnded { get; set; }
    public bool IsFull => ParticipantCount >= RoomCapacity;
}