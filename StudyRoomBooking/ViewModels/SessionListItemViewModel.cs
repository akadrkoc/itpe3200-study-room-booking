namespace StudyRoomBooking.ViewModels;

// One study session as it appears in a list
public class SessionListItemViewModel
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}


