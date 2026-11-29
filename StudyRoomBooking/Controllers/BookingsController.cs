using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Services;
using StudyRoomBooking.ViewModels;
using StudyRoomBooking.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace StudyRoomBooking.Controllers;

public class BookingsController : Controller
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IParticipationRepository _participationRepository;
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        IMessageRepository messageRepository,
        IParticipationRepository participationRepository,
        BookingService bookingService,
        ILogger<BookingsController> logger)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _messageRepository = messageRepository;
        _participationRepository = participationRepository;
        _bookingService = bookingService;
        _logger = logger;
    }

    // BOOKING SEARCH
    public async Task<IActionResult> Index(
        string? subject,
        DateTime? from,
        DateTime? to)
    {
        // Check if any search criteria were entered
        bool hasSearch = !string.IsNullOrWhiteSpace(subject)
                         || from.HasValue
                         || to.HasValue;

        IEnumerable<Booking>? bookings;

        if (hasSearch)
        {
            // Include the entire selected end date
            DateTime? endDateExclusive = to?.Date.AddDays(1);

            bookings = await _bookingRepository.SearchAsync(
                subject, from, endDateExclusive);
        }
        else
        {
            // Show upcoming bookings by default
            bookings = await _bookingRepository.GetUpcomingAsync(DateTime.Today);
        }

        if (bookings == null)
        {
            _logger.LogError("[BookingsController] booking list could not be loaded");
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

        // Keep search values after submitting the form
        ViewData["Subject"] = subject;
        ViewData["From"] = from?.ToString("yyyy-MM-dd");
        ViewData["To"] = to?.ToString("yyyy-MM-dd");

        return View(viewModels);
    }

    // MY BOOKINGS
    // Shows bookings created by the currently logged-in user.
    [Authorize]
    public async Task<IActionResult> MyBookings()
    {
        var currentUser = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(currentUser))
        {
            _logger.LogWarning("[BookingsController] user id missing in MyBookings()");
            return Challenge();
        }

        var bookings = await _bookingRepository.GetByCreatorAsync(currentUser);

        if (bookings == null)
        {
            _logger.LogError("[BookingsController] bookings could not be loaded in MyBookings() for user {User}", currentUser);
            ViewData["ErrorMessage"] = "Your bookings could not be loaded. Please try again later.";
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

        var viewModel = ToDetailsViewModel(booking);

        var messages = await _messageRepository.GetByBookingAsync(id);
        if (messages == null)
        {
            // The booking is still shown, only the messages are missing
            _logger.LogError("[BookingsController] messages could not be loaded in Details() for BookingId {BookingId}", id);
            ViewData["MessageError"] = "The messages could not be loaded. Please try again later.";
        }
        else
        {
            viewModel.Messages = messages
                .Select(m => new MessageListItemViewModel
                {
                    Id = m.Id,
                    Content = m.Content,
                    CreatedAt = m.CreatedAt,
                    BookingId = m.BookingId,
                    CreatedBy = m.CreatedBy,
                    IsAuthor = string.Equals(m.CreatedBy, User.Identity?.Name, StringComparison.OrdinalIgnoreCase)
                })
                .ToList();
        }

        // PARTICIPATION
        viewModel.IsOwner = IsOwner(booking);
        viewModel.HasEnded = booking.EndTime <= DateTime.Now;

        var participants = await _participationRepository.GetByBookingAsync(id);
        if (participants == null)
        {
            // The booking is still shown, only the participants are missing
            _logger.LogError("[BookingsController] participants could not be loaded in Details() for BookingId {BookingId}", id);
            ViewData["ParticipantError"] = "The participants could not be loaded. Please try again later.";
        }
        else
        {
            viewModel.Participants = participants
                .Select(p => p.User.UserName ?? string.Empty)
                .ToList();

            var userId = CurrentUserId();
            viewModel.IsParticipating = userId != null && participants.Any(p => p.UserId == userId);
        }

        // The form for a new message needs to know which booking it belongs to
        viewModel.NewMessage.BookingId = id;

        return View(viewModel);
    }

    //** JOIN AND LEAVE **//
    // POST: /Bookings/Join/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Join(int id)
    {
        var userId = CurrentUserId();
        if (userId == null)
        {
            _logger.LogWarning("[BookingsController] user id missing in Join() for BookingId {BookingId}", id);
            return Challenge();
        }

        // The capacity rule and the other checks are in BookingService
        var result = await _bookingService.JoinBookingAsync(id, userId);

        if (result == JoinResult.BookingNotFound)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Join()", id);
            return NotFound("Booking not found");
        }

        if (result == JoinResult.BookingFailed)
        {
            _logger.LogError("[BookingsController] joining failed in Join() for BookingId {BookingId}", id);
        }

        TempData["ParticipationMessage"] = result switch
        {
            JoinResult.Success => "You joined the session.",
            JoinResult.AlreadyJoined => "You have already joined this session.",
            JoinResult.BookingEnded => "This session has ended and can no longer be joined.",
            JoinResult.BookingFull => "Sorry, this session is full.",
            _ => "Something went wrong. Please try again."
        };

        return RedirectToAction(nameof(Details), "Bookings", new { id }, "participants");
    }

    // POST: /Bookings/Leave/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Leave(int id)
    {
        var userId = CurrentUserId();
        if (userId == null)
        {
            _logger.LogWarning("[BookingsController] user id missing in Leave() for BookingId {BookingId}", id);
            return Challenge();
        }

        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Leave()", id);
            return NotFound("Booking not found");
        }

        // The person who booked counts as a participant and cannot leave (decided by the group).
        // If they can't come, they let the others know in the messages.
        // Checked here on the server, so it also applies to requests sent without the page.
        if (IsOwner(booking))
        {
            _logger.LogWarning("[BookingsController] owner tried to leave their own booking {BookingId}", id);
            TempData["ParticipationMessage"] = "You booked this session, so you can't leave it. If you can't come, let the others know in the messages.";
            return RedirectToAction(nameof(Details), "Bookings", new { id }, "participants");
        }

        var left = await _bookingService.LeaveBookingAsync(id, userId);
        if (!left)
        {
            _logger.LogWarning("[BookingsController] leaving failed in Leave() for BookingId {BookingId}", id);
        }

        TempData["ParticipationMessage"] = left
            ? "You left the session."
            : "You could not leave the session. It may have ended, or you were not attending.";

        return RedirectToAction(nameof(Details), "Bookings", new { id }, "participants");
    }

    //** CREATE **//
    // GET: shows the empty form. roomId is set when coming from a room page.
    [Authorize]
    public async Task<IActionResult> Create(int? roomId)
    {
        // Suggest the next full hour, so the user does not start from an empty field
        var nextHour = DateTime.Now.AddHours(1);
        var start = new DateTime(nextHour.Year, nextHour.Month, nextHour.Day, nextHour.Hour, 0, 0);

        var viewModel = new BookingFormViewModel
        {
            RoomId = roomId,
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
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(BookingFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        // [Required] guarantees a value once the model state is valid
        var roomId = viewModel.RoomId!.Value;

        var overlap = await _bookingService.HasOverlapAsync(
            roomId, viewModel.StartTime, viewModel.EndTime);

        // Null: the check itself failed. Never treat this as "the room is free".
        if (overlap == null)
        {
            _logger.LogError("[BookingsController] overlap check failed in Create() for RoomId {RoomId}", roomId);
            ModelState.AddModelError(string.Empty, "We could not check if the room is available. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        if (overlap == true)
        {
            ModelState.AddModelError(string.Empty, "The room is already booked in this time span. Choose another time or room.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        var booking = new Booking
        {
            RoomId = roomId,
            Subject = viewModel.Subject,
            Topic = viewModel.Topic,
            StartTime = viewModel.StartTime,
            EndTime = viewModel.EndTime,
            CreatedBy = User.Identity?.Name ?? string.Empty
        };

        var saved = await _bookingRepository.AddAsync(booking);

        if (!saved)
        {
            _logger.LogError("[BookingsController] booking creation failed in Create() for RoomId {RoomId}", roomId);
            ModelState.AddModelError(string.Empty, "The booking could not be saved. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        // The person who books counts as a participant (decided by the group),
        // so they are added right away and take one of the seats.
        var creatorId = CurrentUserId();
        if (creatorId != null)
        {
            var joinResult = await _bookingService.JoinBookingAsync(booking.Id, creatorId);
            if (joinResult != JoinResult.Success)
            {
                _logger.LogWarning("[BookingsController] creator could not be added to booking {BookingId}: {Result}", booking.Id, joinResult);
            }
        }

        return RedirectToAction(nameof(Details), new { id = booking.Id });
    }

    //** EDIT **//
    // GET: shows the form filled with the existing booking
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Edit()", id);
            return NotFound("Booking not found");
        }

        if (!IsOwner(booking))
        {
            _logger.LogWarning("[BookingsController] user {User} attempted to edit booking {BookingId} without permission", User.Identity?.Name, id);
            return Forbid();
        }

        var viewModel = new BookingFormViewModel
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            Subject = booking.Subject,
            Topic = booking.Topic,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = booking.CreatedBy
        };

        if (!await PopulateRoomsAsync(viewModel))
        {
            return NotFound("Room list not found");
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(BookingFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        var existingBooking = await _bookingRepository.GetByIdAsync(viewModel.Id);

        if (existingBooking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Edit()", viewModel.Id);
            return NotFound("Booking not found");
        }

        if (!IsOwner(existingBooking))
        {
            _logger.LogWarning("[BookingsController] user {User} attempted to edit booking {BookingId} without permission", User.Identity?.Name, viewModel.Id);
            return Forbid();
        }

        var roomId = viewModel.RoomId!.Value;

        // The booking's own id is excluded, so it does not collide with itself
        var overlap = await _bookingService.HasOverlapAsync(
            roomId, viewModel.StartTime, viewModel.EndTime, viewModel.Id);

        if (overlap == null)
        {
            _logger.LogError("[BookingsController] overlap check failed in Edit() for BookingId {BookingId}", viewModel.Id);
            ModelState.AddModelError(string.Empty, "We could not check if the room is available. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        if (overlap == true)
        {
            ModelState.AddModelError(string.Empty, "The room is already booked in this time span. Choose another time or room.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        // Built from the form, not loaded with its old Room, so a changed
        // RoomId cannot be overridden by a stale navigation property
        var booking = new Booking
        {
            Id = viewModel.Id,
            RoomId = roomId,
            Subject = viewModel.Subject,
            Topic = viewModel.Topic,
            StartTime = viewModel.StartTime,
            EndTime = viewModel.EndTime,
            CreatedBy = existingBooking.CreatedBy
        };

        var updated = await _bookingRepository.UpdateAsync(booking);

        if (!updated)
        {
            _logger.LogError("[BookingsController] booking update failed in Edit() for BookingId {BookingId}", viewModel.Id);
            ModelState.AddModelError(string.Empty, "The changes could not be saved. Please try again.");
            await PopulateRoomsAsync(viewModel);
            return View(viewModel);
        }

        return RedirectToAction(nameof(Details), new { id = booking.Id });
    }


    //** DELETE **//
    // GET: asks the user to confirm before anything is deleted
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Delete()", id);
            return NotFound("Booking not found");
        }


        if (!IsOwner(booking))
        {
            _logger.LogWarning("[BookingsController] user {User} attempted to delete booking {BookingId} without permission", User.Identity?.Name, id);
            return Forbid();
        }

        var viewModel = ToDetailsViewModel(booking);

        // Used to warn the owner that the others will lose their spot
        var participants = await _participationRepository.GetByBookingAsync(id);
        if (participants != null)
        {
            viewModel.Participants = participants
                .Select(p => p.User.UserName ?? string.Empty)
                .ToList();
        }

        return View(viewModel);
    }

    // POST: the actual deletion. Same URL as the GET above.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {

        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in DeleteConfirmed()", id);
            return NotFound("Booking not found");
        }

        if (!IsOwner(booking))
        {
            _logger.LogWarning("[BookingsController] user {User} attempted to delete booking {BookingId} without permission", User.Identity?.Name, id);
            return Forbid();
        }

        var deleted = await _bookingRepository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogError("[BookingsController] booking deletion failed for BookingId {BookingId}", id);
            return BadRequest("Booking deletion failed");
        }

        return RedirectToAction(nameof(Index));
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

    private static BookingDetailsViewModel ToDetailsViewModel(Booking booking)
    {
        return new BookingDetailsViewModel
        {
            Id = booking.Id,
            Subject = booking.Subject,
            Topic = booking.Topic,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = booking.CreatedBy,
            RoomId = booking.RoomId,
            RoomName = booking.Room?.Name ?? string.Empty,
            RoomLocation = booking.Room?.Location ?? string.Empty,
            RoomCapacity = booking.Room?.Capacity ?? 0
        };
    }

    private bool IsOwner(Booking booking)
    {
        var currentUser = User.Identity?.Name;
        return !string.IsNullOrWhiteSpace(currentUser) && string.Equals(currentUser, booking.CreatedBy, StringComparison.OrdinalIgnoreCase);
    }
    // The id of the logged-in user, or null if no one is logged in
    private string? CurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}