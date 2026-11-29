using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Api.DTOs;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Models;
using StudyRoomBooking.Services;
using System.Security.Claims;

namespace StudyRoomBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;
    private readonly IParticipationRepository _participationRepository;

    public BookingsController(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        IParticipationRepository participationRepository,
        BookingService bookingService,
        ILogger<BookingsController> logger)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _participationRepository = participationRepository;
        _bookingService = bookingService;
        _logger = logger;
    }

    // GET: /api/bookings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
    {
        // Show upcoming bookings only.
        var bookings = await _bookingRepository.GetUpcomingAsync(DateTime.Today);

        if (bookings == null)
        {
            _logger.LogError(
                "[BookingsController] GetUpcomingAsync() failed in GetAll()");

            return StatusCode(500, "Could not retrieve upcoming bookings.");
        }

        var result = bookings.Select(booking => new BookingDto
        {
            Id = booking.Id,
            Subject = booking.Subject,
            Topic = booking.Topic,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = AuthorFor(booking),
            RoomId = booking.RoomId,
            RoomName = booking.Room?.Name ?? string.Empty
        });

        return Ok(result);
    }

    // GET: /api/bookings/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDetailsDto>> GetById(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in GetById()", id);
            return NotFound("Booking not found.");
        }

        // The number of participants is shown to everyone, the names only to logged-in users
        var participants = await _participationRepository.GetByBookingAsync(id);

        if (participants == null)
        {
            _logger.LogError(
                "[BookingsController] Failed to load participants in GetById() for BookingId {BookingId}",
                id);

            return StatusCode(500, "Could not load booking.");
        }

        var result = new BookingDetailsDto
        {
            Id = booking.Id,
            Subject = booking.Subject,
            Topic = booking.Topic,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = AuthorFor(booking),
            RoomId = booking.RoomId,
            RoomName = booking.Room?.Name ?? string.Empty,
            RoomCapacity = booking.Room?.Capacity ?? 0,
            ParticipantCount = participants.Count()
        };

        return Ok(result);
    }

    // POST: /api/bookings
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateBookingDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(userName))
        {
            _logger.LogWarning("[BookingsController] user missing in Create()");
            return Unauthorized();
        }

        if (dto.StartTime <= DateTime.Now ||
            dto.EndTime <= dto.StartTime)
        {
            _logger.LogWarning("[BookingsController] invalid time range in Create() for user {UserName}", dto.RoomId);
            return BadRequest("Please select a valid future time range.");
        }

        var room = await _roomRepository.GetByIdAsync(dto.RoomId);

        if (room == null)
        {
            _logger.LogWarning("[BookingsController] room {RoomId} not found in Create()", dto.RoomId);
            return NotFound("Room not found.");
        }

        var overlap = await _bookingService.HasOverlapAsync(
            dto.RoomId, dto.StartTime, dto.EndTime);

        if (overlap == null)
        {
            _logger.LogError(
                "[BookingsController] Overlap check failed in Create() for RoomId {RoomId}",
                dto.RoomId);

            return StatusCode(500, "Could not check room availability.");
        }

        if (overlap == true)
        {
            _logger.LogWarning("[BookingsController] overlap for RoomId {RoomId} in Create()", dto.RoomId);
            return Conflict("The room is already booked at this time.");
        }

        var booking = new Booking
        {
            Subject = dto.Subject,
            Topic = dto.Topic,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            RoomId = dto.RoomId,
            CreatedBy = userName
        };

        var saved = await _bookingRepository.AddAsync(booking);

        if (!saved)
        {
            _logger.LogError(
                "[BookingsController] Failed to create booking for RoomId {RoomId}",
                dto.RoomId);

            return StatusCode(500, "Could not create booking.");
        }

        // The booking creator counts as a participant.
        var joinResult = await _bookingService.JoinBookingAsync(
            booking.Id, userId);

        if (joinResult != JoinResult.Success)
        {
            _logger.LogError(
                "Could not add creator to booking {BookingId}: {Result}",
                booking.Id, joinResult);

            // Try to remove the incomplete booking.
            var deleted = await _bookingRepository.DeleteAsync(booking.Id);

            if (!deleted)
            {
                _logger.LogError(
                    "Could not roll back booking {BookingId}",
                    booking.Id);
            }

            return StatusCode(500, "Could not complete booking creation.");
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = booking.Id },
            new BookingDto
            {
                Id = booking.Id,
                Subject = booking.Subject,
                Topic = booking.Topic,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                CreatedBy = booking.CreatedBy,
                RoomId = booking.RoomId,
                RoomName = room.Name
            });
    }
    // PUT: /api/bookings/{id}
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
    {
        var currentUser = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(currentUser))
        {
            _logger.LogWarning("[BookingsController] user missing in Update()");
            return Unauthorized();
        }

        var existingBooking = await _bookingRepository.GetByIdAsync(id);

        if (existingBooking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Update()", id);
            return NotFound("Booking not found.");
        }

        // Only the creator of the booking can update it.
        if (!string.Equals(existingBooking.CreatedBy, currentUser, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("[BookingsController] user {User} tried to update booking {BookingId} without permission", currentUser, id);
            return Forbid();
        }

        if (dto.StartTime <= DateTime.Now ||
            dto.EndTime <= dto.StartTime)
        {
            _logger.LogWarning("[BookingsController] invalid time range in Update() for BookingId {BookingId}", id);
            return BadRequest("Please select a valid future time range.");
        }

        // Check room existence without loading or tracking its bookings.
        var roomExists = await _roomRepository.ExistsAsync(dto.RoomId);

        if (roomExists == null)
        {
            _logger.LogError(
                "[BookingsController] failed to check room existence in Update() for RoomId {RoomId}",
                dto.RoomId);

            return StatusCode(500, "Could not check room existence.");
        }

        if (roomExists == false)
        {
            _logger.LogWarning("[BookingsController] room {RoomId} not found in Update()", dto.RoomId);
            return NotFound("Room not found.");
        }

        var overlap = await _bookingService.HasOverlapAsync(
            dto.RoomId, dto.StartTime, dto.EndTime, id);

        if (overlap == null)
        {
            _logger.LogError(
                "[BookingsController] Overlap check failed in Update() for BookingId {BookingId}",
                id);

            return StatusCode(500, "Could not check room availability.");
        }

        if (overlap == true)
        {
            _logger.LogWarning("[BookingsController] overlap for BookingId {BookingId} in Update()", id);
            return Conflict("The room is already booked at this time.");
        }

        existingBooking.Subject = dto.Subject;
        existingBooking.Topic = dto.Topic;
        existingBooking.StartTime = dto.StartTime;
        existingBooking.EndTime = dto.EndTime;
        existingBooking.RoomId = dto.RoomId;
        // Avoid updating the old Room navigation property.
        existingBooking.Room = null;

        // Update the booking in the repository
        var updated = await _bookingRepository.UpdateAsync(existingBooking);

        if (!updated)
        {
            _logger.LogError(
                "[BookingsController] Failed to update booking {BookingId}",
                id);

            return StatusCode(500, "Could not update booking.");
        }

        return NoContent();
    }

    // DELETE: /api/bookings/{id}
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUser = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(currentUser))
        {
            _logger.LogWarning("[BookingsController] user missing in Delete()");
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Delete()", id);
            return NotFound("Booking not found.");
        }

        // Only the creator of the booking can delete it.
        if (!string.Equals(booking.CreatedBy, currentUser, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("[BookingsController] user {User} tried to delete booking {BookingId} without permission", currentUser, id);
            return Forbid();
        }

        var deleted = await _bookingRepository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogError(
                "[BookingsController] Failed to delete booking {BookingId}",
                id);

            return StatusCode(500, "Could not delete booking.");
        }

        return NoContent();
    }

    // POST: /api/bookings/{id}/join
    [HttpPost("{id}/join")]
    [Authorize]
    public async Task<IActionResult> Join(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("[BookingsController] user missing in Join()");
            return Unauthorized();
        }

        var result = await _bookingService.JoinBookingAsync(id, userId);

        return result switch
        {
            JoinResult.Success => NoContent(),
            JoinResult.BookingNotFound => NotFound("Booking not found."),
            JoinResult.BookingEnded => BadRequest("This booking has already ended."),
            JoinResult.AlreadyJoined => Conflict("You have already joined this booking."),
            JoinResult.BookingFull => Conflict("This booking is full."),
            _ => JoinFailed(id)
        };
    }

    private IActionResult JoinFailed(int bookingId)
    {
        _logger.LogError(
            "[BookingsController] Failed to join booking {BookingId}",
            bookingId);

        return StatusCode(500, "Could not join booking.");
    }

    // POST: /api/bookings/{id}/leave
    [HttpPost("{id}/leave")]
    [Authorize]
    public async Task<IActionResult> Leave(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUser = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(currentUser))
        {
            _logger.LogWarning("[BookingsController] user missing in Leave()");
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in Leave()", id);
            return NotFound("Booking not found.");
        }

        // The booking creator counts as a participant and cannot leave.
        if (string.Equals(booking.CreatedBy, currentUser, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("[BookingsController] owner tried to leave own booking {BookingId}", id);
            return Conflict("You cannot leave your own booking.");
        }

        var left = await _bookingService.LeaveBookingAsync(id, userId);

        if (!left)
        {
            _logger.LogWarning(
                "[BookingsController] Could not leave booking {BookingId}",
                id);

            return BadRequest("Could not leave booking. It may have ended, or you were not participating.");
        }

        return NoContent();
    }

    // GET: /api/bookings/{id}/participants
    // Names are email addresses, so only logged-in users can see them
    [HttpGet("{id}/participants")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ParticipantDto>>> GetParticipants(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[BookingsController] booking {BookingId} not found in GetParticipants()", id);
            return NotFound("Booking not found.");
        }

        var participants = await _participationRepository.GetByBookingAsync(id);

        if (participants == null)
        {
            _logger.LogError(
                "[BookingsController] Failed to load participants for BookingId {BookingId}",
                id);

            return StatusCode(500, "Could not load participants.");
        }

        var result = participants.Select(participant => new ParticipantDto
        {
            Name = participant.User.UserName ?? string.Empty
        });

        return Ok(result);
    }
    
    // The creator's email is only sent to logged-in users.
    private string AuthorFor(Booking booking) =>
        User.Identity?.IsAuthenticated == true ? booking.CreatedBy : string.Empty;
}