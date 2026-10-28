using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Models;
using StudyRoomBooking.ViewModels;

namespace StudyRoomBooking.Controllers;

// Messages are written on the booking page, so every action
// sends the user back there when it is done.
// Only logged-in users can write, edit or delete messages.
[Authorize]
public class MessagesController : Controller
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

    // POST: /Messages/Create (the form is on the booking page)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MessageFormViewModel viewModel)
    {
        var booking = await _bookingRepository.GetByIdAsync(viewModel.BookingId);
        if (booking == null)
        {
            _logger.LogWarning("[MessagesController] booking {BookingId} not found in Create()", viewModel.BookingId);
            return NotFound("Booking not found");
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var message = new Message
        {
            Content = viewModel.Content,
            BookingId = viewModel.BookingId,
            CreatedAt = DateTime.Now
        };

        var created = await _messageRepository.AddAsync(message);
        if (!created)
        {
            _logger.LogError("[MessagesController] message creation failed in Create() for BookingId {BookingId}", viewModel.BookingId);
            ModelState.AddModelError(string.Empty, "The message could not be posted. Please try again.");
            return View(viewModel);
        }

        return BackToBooking(viewModel.BookingId);
    }

    // GET: /Messages/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var message = await _messageRepository.GetByIdAsync(id);
        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in Edit()", id);
            return NotFound("Message not found");
        }

        var viewModel = new MessageFormViewModel
        {
            Id = message.Id,
            BookingId = message.BookingId,
            Content = message.Content
        };

        return View(viewModel);
    }

    // POST: /Messages/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MessageFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var message = await _messageRepository.GetByIdAsync(viewModel.Id);
        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in Edit()", viewModel.Id);
            return NotFound("Message not found");
        }

        // Only the text can change. The booking and time stay as they were.
        message.Content = viewModel.Content;

        var updated = await _messageRepository.UpdateAsync(message);
        if (!updated)
        {
            _logger.LogError("[MessagesController] message update failed in Edit() for MessageId {MessageId}", viewModel.Id);
            ModelState.AddModelError(string.Empty, "The changes could not be saved. Please try again.");
            return View(viewModel);
        }

        return BackToBooking(message.BookingId);
    }

    // GET: /Messages/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var message = await _messageRepository.GetByIdAsync(id);
        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in Delete()", id);
            return NotFound("Message not found");
        }

        var viewModel = new MessageListItemViewModel
        {
            Id = message.Id,
            Content = message.Content,
            CreatedAt = message.CreatedAt,
            BookingId = message.BookingId
        };

        return View(viewModel);
    }

    // POST: /Messages/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Loaded first so we know which booking to go back to
        var message = await _messageRepository.GetByIdAsync(id);
        if (message == null)
        {
            _logger.LogWarning("[MessagesController] message {MessageId} not found in DeleteConfirmed()", id);
            return NotFound("Message not found");
        }

        var deleted = await _messageRepository.DeleteAsync(id);
        if (!deleted)
        {
            _logger.LogError("[MessagesController] message deletion failed for MessageId {MessageId}", id);
            return BadRequest("Message deletion failed");
        }

        return BackToBooking(message.BookingId);
    }

    // Goes back to the booking page, scrolled down to the messages
    private IActionResult BackToBooking(int bookingId)
    {
        return RedirectToAction("Details", "Bookings", new { id = bookingId }, "messages");
    }
}