namespace StudyRoomBooking.ViewModels;

public class RoomDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public bool IsAvailableNow { get; set; }
    public DateTime? BusyUntil { get; set; }

    // Future sessions only, sorted by start time
    public List<SessionListItemViewModel> UpcomingSessions { get; set; } = new();
}
