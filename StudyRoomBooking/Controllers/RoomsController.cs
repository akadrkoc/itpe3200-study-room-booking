using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.TemporaryData;
using StudyRoomBooking.ViewModels;

namespace StudyRoomBooking.Controllers;

public class RoomsController : Controller
{
    public IActionResult Index()
    {
        var now = DateTime.Now;
        var rooms = SampleRooms.All()
            .Select(room =>
            {
                var current = room.Bookings
                .FirstOrDefault(b => b.StartTime <= now && b.EndTime > now);

                return new RoomListItemViewModel
                {
                    Id = room.Id,
                    Name = room.Name,
                    Location = room.Location,
                    Capacity = room.Capacity,
                    IsAvailableNow = current is null,
                    BusyUntil = current?.EndTime,
                    CurrentSubject = current?.Subject
                };
            })
            .ToList();

        return View(rooms);
    }

    public IActionResult Details(int id)
    {

        var room = SampleRooms.All().FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
        }

        var now = DateTime.Now;
        var current = room.Bookings.FirstOrDefault(b => b.StartTime <= now && b.EndTime > now);


        var viewModel = new RoomDetailsViewModel
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity,
            IsAvailableNow = current is null,
            BusyUntil = current?.EndTime,
            CurrentSubject = current?.Subject
        };





        return View(viewModel);


    }

}

