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
                // The booking that covers the current time, if there is one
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
        var now = DateTime.Now;

        var room = SampleRooms.All().FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
        }

        var current = room.Bookings
            .FirstOrDefault(b => b.StartTime <= now && b.EndTime > now);

        var viewModel = new RoomDetailsViewModel
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity,
            IsAvailableNow = current is null,
            BusyUntil = current?.EndTime,
            CurrentSubject = current?.Subject,
            UpcomingSessions = room.Bookings
                .Where(b => b.StartTime > now)
                .OrderBy(b => b.StartTime)
                .Select(b => new SessionListItemViewModel
                {
                    Id = b.Id,
                    Subject = b.Subject,
                    Topic = b.Topic,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime
                })
                .ToList()
        };

        return View(viewModel);
    }
}