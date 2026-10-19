
using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.ViewModels;

namespace StudyRoomBooking.Controllers;

public class RoomsController : Controller
{
    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(IRoomRepository roomRepository, ILogger<RoomsController> logger)
    {
        _roomRepository = roomRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? search, int? minCapacity)
    {
        var now = DateTime.Now;
        var rooms = await _roomRepository.GetAllAsync();

        if (rooms == null)
        {
            _logger.LogError("[RoomsController] room list not found in GetAllAsync()");
            return NotFound("Room list not found");
        }

        // Search rooms by name or location
        var filteredRooms = rooms
            .Where(r =>
                (string.IsNullOrWhiteSpace(search) ||
                r.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Location.Contains(search, StringComparison.OrdinalIgnoreCase))
                &&
                (!minCapacity.HasValue || r.Capacity >= minCapacity.Value))
            .ToList();

        var viewModels = filteredRooms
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

        // Keep the search text after submitting the form
        ViewData["Search"] = search;
        ViewData["MinCapacity"] = minCapacity;
        
        return View(viewModels);
    }

    public async Task<IActionResult> Details(int id)
    {
        var now = DateTime.Now;
        var room = await _roomRepository.GetByIdAsync(id);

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