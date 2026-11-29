using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Api.DTOs;
using StudyRoomBooking.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Api.Controllers;

[ApiController]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _messageRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(
        IMessageRepository messageRepository,
        IBookingRepository bookingRepository,
        ILogger<MessagesController> logger)
    {
        _messageRepository = messageRepository;
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    // GET: /api/bookings/{id}/messages
    [HttpGet("api/bookings/{id}/messages")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetByBooking(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[MessagesController] booking {BookingId} not found in GetByBooking()", id);
            return NotFound("Booking not found.");
        }

        var messages = await _messageRepository.GetByBookingAsync(id);

        if (messages == null)
        {
            _logger.LogError(
                "[MessagesController] Failed to load messages for BookingId {BookingId}",
                id);

            return StatusCode(500, "Could not load messages.");
        }

        return Ok(messages.Select(ToDto));
    }

    // POST: /api/bookings/{id}/messages
    [HttpPost("api/bookings/{id}/messages")]
    [Authorize]
    public async Task<IActionResult> Create(int id, CreateMessageDto dto)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("[MessagesController] booking {BookingId} not found in Create()", id);
            return NotFound("Booking not found.");
        }

        var message = new Message
        {
            Content = dto.Content,
            BookingId = id,
            CreatedAt = DateTime.Now,
            CreatedBy = User.Identity?.Name ?? string.Empty
        };

        var created = await _messageRepository.AddAsync(message);

        if (!created)
        {
            _logger.LogError(
                "[MessagesController] Failed to create message for BookingId {BookingId}",
                id);

            return StatusCode(500, "Could not create message.");
        }

        return CreatedAtAction(nameof(GetById), new { id = message.Id }, ToDto(message));
    }

    // GET: /api/messages/{id}
    [HttpGet("api/messages/{id}")]
    public async Task<ActionResult<MessageDto>> GetById(int id)
    {
        var message = await _messageRepository.GetByIdAsync(id);

        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in GetById()", id);
            return NotFound("Message not found.");
        }

        return Ok(ToDto(message));
    }

    // PUT: /api/messages/{id}
    [HttpPut("api/messages/{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, UpdateMessageDto dto)
    {
        var message = await _messageRepository.GetByIdAsync(id);

        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in Update()", id);
            return NotFound("Message not found.");
        }

        if (!IsAuthor(message))
        {
            _logger.LogWarning(
                "[MessagesController] user {User} tried to update message {MessageId} without permission",
                User.Identity?.Name, id);

            return Forbid();
        }

        // Only the content can change.
        message.Content = dto.Content;

        var updated = await _messageRepository.UpdateAsync(message);

        if (!updated)
        {
            _logger.LogError(
                "[MessagesController] Failed to update message {MessageId}",
                id);

            return StatusCode(500, "Could not update message.");
        }

        return NoContent();
    }

    // DELETE: /api/messages/{id}
    [HttpDelete("api/messages/{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var message = await _messageRepository.GetByIdAsync(id);

        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in Delete()", id);
            return NotFound("Message not found.");
        }

        if (!IsAuthor(message))
        {
            _logger.LogWarning(
                "[MessagesController] user {User} tried to delete message {MessageId} without permission",
                User.Identity?.Name, id);

            return Forbid();
        }

        var deleted = await _messageRepository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogError(
                "[MessagesController] Failed to delete message {MessageId}",
                id);

            return StatusCode(500, "Could not delete message.");
        }

        return NoContent();
    }
    
    // Only the author may edit or delete a message. Same rule as in Subapp 1.
    private bool IsAuthor(Message message) =>
        string.Equals(message.CreatedBy, User.Identity?.Name, StringComparison.OrdinalIgnoreCase);

    // The author's email is only sent to logged-in users.
    private MessageDto ToDto(Message message) => new()
    {
        Id = message.Id,
        Content = message.Content,
        CreatedAt = message.CreatedAt,
        BookingId = message.BookingId,
        CreatedBy = User.Identity?.IsAuthenticated == true ? message.CreatedBy : string.Empty
    };
}