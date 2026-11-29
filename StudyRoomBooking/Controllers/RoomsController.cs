
using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.ViewModels;
using StudyRoomBooking.Models;
using Microsoft.AspNetCore.Authorization;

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
            _logger.LogWarning("[RoomsController] room {RoomId} not found in Details()", id);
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
    // GET: /Rooms/Create
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create()
    {
        return View(new RoomFormViewModel());
    }

    // POST: /Rooms/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(RoomFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var room = new Room
        {
            Name = viewModel.Name,
            Location = viewModel.Location,
            Capacity = viewModel.Capacity!.Value
        };

        var created = await _roomRepository.AddAsync(room);
        if (!created)
        {
            _logger.LogError("[RoomsController] AddAsync failed for room {RoomName}", room.Name);
            ModelState.AddModelError(string.Empty, "The room could not be saved. Please try again.");
            return View(viewModel);
        }

        return RedirectToAction(nameof(Details), new { id = room.Id });
    }

    // GET: /Rooms/Edit/5
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room is null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in Edit()", id);
            return NotFound();
        }

        var viewModel = new RoomFormViewModel
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity
        };

        return View(viewModel);
    }

    // POST: /Rooms/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(RoomFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var room = new Room
        {
            Id = viewModel.Id,
            Name = viewModel.Name,
            Location = viewModel.Location,
            Capacity = viewModel.Capacity!.Value
        };

        var updated = await _roomRepository.UpdateAsync(room);
        if (!updated)
        {
            _logger.LogError("[RoomsController] UpdateAsync failed for room {RoomId}", room.Id);
            ModelState.AddModelError(string.Empty, "The changes could not be saved. Please try again.");
            return View(viewModel);
        }

        return RedirectToAction(nameof(Details), new { id = room.Id });
    }

    // GET: /Rooms/Delete/5
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room is null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in Delete()", id);
            return NotFound();
        }

        return View(ToDeleteViewModel(room));
    }

    // POST: /Rooms/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room is null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in DeleteConfirmed()", id);
            return NotFound();
        }

        // A room with active bookings cannot be deleted.
        // Checked again here in case the bookings changed after the page was opened.
        var viewModel = ToDeleteViewModel(room);
        if (!viewModel.CanDelete)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} has active bookings and cannot be deleted", id);
            return View("Delete", viewModel);
        }

        var deleted = await _roomRepository.DeleteAsync(id);
        if (!deleted)
        {
            _logger.LogError("[RoomsController] DeleteAsync failed for room {RoomId}", id);
            return BadRequest("Room deletion failed");
        }

        return RedirectToAction(nameof(Index));
    }

    private static RoomDeleteViewModel ToDeleteViewModel(Room room)
    {
        var now = DateTime.Now;

        return new RoomDeleteViewModel
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            ActiveBookingCount = room.Bookings.Count(b => b.EndTime > now)
        };
    }
}