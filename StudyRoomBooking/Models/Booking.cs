namespace StudyRoomBooking.Models;

public class Booking
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public ICollection<Message> Messages { get; set; } = new List<Message>();

    public ICollection<Participation> Participations { get; set; } = new List<Participation>();
}