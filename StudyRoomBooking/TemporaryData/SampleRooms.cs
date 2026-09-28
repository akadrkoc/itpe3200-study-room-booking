using StudyRoomBooking.Models;

namespace StudyRoomBooking.TemporaryData;


//DENNE KODEN ER MIDLERTIDIG, OG ER BARE HER FOR Å GI EKSEMPLER PÅ DATA. I EN VIRKELIG APPLIKASJON VIL DATAENE KOMME FRA EN DATABASE ELLER ANDRE KILDER. 
//SKAL SLETTES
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

        p35.Bookings.Add(new Booking
        {
            Id = 2,
            RoomId = p35.Id,
            Subject = "DATA2410",
            Topic = "Exam preparation",
            StartTime = now.AddDays(1).AddHours(2),
            EndTime = now.AddDays(1).AddHours(4),
            CreatedBy = "Jonas"
        });

        p32.Bookings.Add(new Booking
        {
            Id = 3,
            RoomId = p32.Id,
            Subject = "ITPE3100",
            Topic = "Group work",
            StartTime = now.AddHours(3),
            EndTime = now.AddHours(5),
            CreatedBy = "Student 1"
        });
        return new List<Room> { p35, p32, p52 };


    }
}