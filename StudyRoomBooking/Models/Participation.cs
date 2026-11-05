using Microsoft.AspNetCore.Identity;

namespace StudyRoomBooking.Models;

public class Participation
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public IdentityUser User { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.Now;
}