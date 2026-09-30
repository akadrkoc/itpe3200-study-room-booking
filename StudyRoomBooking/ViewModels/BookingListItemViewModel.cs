namespace StudyRoomBooking.ViewModels;


public class BookingListItemViewModel
{
    public int Id { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}



