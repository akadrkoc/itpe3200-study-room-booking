using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Services;
using StudyRoomBooking.ViewModels;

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
}