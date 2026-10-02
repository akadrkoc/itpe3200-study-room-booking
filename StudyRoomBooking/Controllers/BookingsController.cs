using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Services;
using StudyRoomBooking.ViewModels;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Controllers;

public class BookingsController : Controller
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        BookingService bookingService,
        ILogger<BookingsController> logger)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _bookingService = bookingService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        //From the start of today, 
        var bookings = await _bookingRepository.GetUpcomingAsync(DateTime.Today);

        if (bookings == null)
        {
         _logger.LogError("[BookingsController] booking list not found in GetAllFromDateAsync()");
         ViewData["ErrorMessage"] = "Booking list could not be loaded. Please try again later.";
         return View(new List<BookingListItemViewModel>());
        }

        var viewModels = bookings.Select(b => new BookingListItemViewModel
        {
            Id = b.Id,
            Subject = b.Subject,
            Topic = b.Topic,
            RoomName = b.Room?.Name ?? string.Empty,
            StartTime = b.StartTime,
            EndTime = b.EndTime
        })
        .ToList();

    return View(viewModels);
    }


    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Details()", id);
            return NotFound("Booking not found");
        }

        var viewModel = new BookingDetailsViewModel
        {
            Id = booking.Id,
            Subject = booking.Subject,
            Topic = booking.Topic,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = booking.CreatedBy,
            RoomId = booking.Room?.Id ?? 0,
            RoomName = booking.Room?.Name ?? string.Empty,
            RoomLocation = booking.Room?.Location ?? string.Empty,
            RoomCapacity = booking.Room?.Capacity ?? 0
        };
        return View(viewModel);
    }
    // GET: shows the empty form. roomId is set when coming from a room page.
    public async Task<IActionResult> Create(int? roomId)
    {
        // Suggest the next full hour, so the user does not start from an empty field
        var nextHour = DateTime.Now.AddHours(1);
        var start = new DateTime(nextHour.Year, nextHour.Month, nextHour.Day, nextHour.Hour, 0, 0);

        var viewModel = new BookingFormViewModel
        {
            RoomId = roomId ?? 0,
            StartTime = start,
            EndTime = start.AddHours(2)
        };

        if (!await PopulateRoomsAsync(viewModel))
        {
            return NotFound("Room list not found");
        }

        return View(viewModel);
    }

    // POST: receives the filled-in form
    [HttpPost]
    [ValidateAntiForgeryToken] // Prevents cross-site request forgery (CSRF) attacks(from ITPE3100)
    public async Task<IActionResult> Create(BookingFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        var overlap = await _bookingService.HasOverlapAsync(
            viewModel.RoomId, viewModel.StartTime, viewModel.EndTime);

        // Null: the check itself failed. Never treat this as "the room is free".
        if (overlap == null)
        {
            _logger.LogError("[BookingsController] overlap check failed in Create() for RoomId {RoomId}", viewModel.RoomId);
            ModelState.AddModelError(string.Empty, "We could not check if the room is available. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        // True: the room is taken
        if (overlap == true)
        {
            ModelState.AddModelError(string.Empty, "The room is already booked in this time span. Choose another time or room.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        // False: the room is free
        var booking = new Booking
        {
            RoomId = viewModel.RoomId,
            Subject = viewModel.Subject,
            Topic = viewModel.Topic,
            StartTime = viewModel.StartTime,
            EndTime = viewModel.EndTime,
            CreatedBy = viewModel.CreatedBy
        };

        var saved = await _bookingRepository.AddAsync(booking);

        if (!saved)
        {
            _logger.LogError("[BookingsController] booking creation failed in Create() for RoomId {RoomId}", viewModel.RoomId);
            ModelState.AddModelError(string.Empty, "The booking could not be saved. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        return RedirectToAction(nameof(Details), new { id = booking.Id });
    }

    // Fills the room dropdown. Must run every time the form is shown,
    // because the list is not posted back with the form.
    private async Task<bool> PopulateRoomsAsync(BookingFormViewModel viewModel)
    {
        var rooms = await _roomRepository.GetAllAsync();

        if (rooms == null)
        {
            _logger.LogError("[BookingsController] room list not found in PopulateRoomsAsync()");
            viewModel.AvailableRooms = new SelectList(Enumerable.Empty<SelectListItem>());
            return false;
        }

        viewModel.AvailableRooms = new SelectList(rooms, "Id", "Name", viewModel.RoomId);
        return true;
    }
}