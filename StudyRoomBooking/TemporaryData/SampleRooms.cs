using StudyRoomBooking.Models;

namespace StudyRoomBooking.TemporaryData;

public static class SampleRooms
{
    public static List<Room> All()
    {
        var now = DateTime.Now;
        var p35 = new Room { Id = 1, Name = "Room P35-101", Location = "Pilestredet 35", Capacity = 4 };
        var p32 = new Room { Id = 2, Name = "Room P32-201", Location = "Pilestredet 32", Capacity = 12 };
        var p52 = new Room { Id = 3, Name = "Room P52-301", Location = "Pilestredet 52", Capacity = 8 };

        p32.Bookings.Add(new Booking
        {
            Id = 1,
            RoomId = p32.Id,
            Subject = "ITPE3200",
            Topic = "Study Room Booking",
            StartTime = now.AddMinutes(-30),
            EndTime = now.AddMinutes(90),
            CreatedBy = "Elias",
        });
        return new List<Room> { p35, p32, p52 };
    }
}