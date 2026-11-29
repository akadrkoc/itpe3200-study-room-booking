using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Api.DTOs;
using StudyRoomBooking.Data.Repositories;
using StudyRoomBooking.Models;
using Microsoft.AspNetCore.Authorization;

namespace StudyRoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(
        IRoomRepository roomRepository,
        ILogger<RoomsController> logger)
    {
        _roomRepository = roomRepository;
        _logger = logger;
    }

    // GET: /api/rooms
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetAll()
    {
        var rooms = await _roomRepository.GetAllAsync();

        if (rooms == null)
        {
            _logger.LogError("[RoomsController] room list could not be loaded in GetAll()");
            return StatusCode(500, "Could not load rooms.");
        }

        var result = rooms.Select(room => new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity
        });

        return Ok(result);
    }

    // GET: /api/rooms/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetById(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in GetById()", id);
            return NotFound("Room not found.");
        }

        var result = new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity
        };

        return Ok(result);
    }

    // POST: /api/rooms
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateRoomDto dto)
    {
        var room = new Room
        {
            Name = dto.Name,
            Location = dto.Location,
            Capacity = dto.Capacity!.Value
        };

        var created = await _roomRepository.AddAsync(room);

        if (!created)
        {
            _logger.LogError("[RoomsController] Failed to create room: {RoomName}", room.Name);
            return StatusCode(500, "Could not create room.");
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Location = room.Location,
                Capacity = room.Capacity
            });
    }
    // PUT: /api/rooms/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateRoomDto dto)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in Update()", id);
            return NotFound("Room not found.");
        }

        room.Name = dto.Name;
        room.Location = dto.Location;
        room.Capacity = dto.Capacity!.Value;

        var updated = await _roomRepository.UpdateAsync(room);

        if (!updated)
        {
            _logger.LogError("[RoomsController] Failed to update room with ID {RoomId}", id);
            return StatusCode(500, "Could not update room.");
        }

        return NoContent();
    }

    // DELETE: /api/rooms/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
        {
            _logger.LogWarning("[RoomsController] room {RoomId} not found in Delete()", id);
            return NotFound("Room not found.");
        }

        // Protect rooms with ongoing or future bookings.
        if (room.Bookings.Any(b => b.EndTime > DateTime.Now))
        {
            _logger.LogWarning("[RoomsController] room {RoomId} has active bookings and cannot be deleted", id);
            return Conflict("Cannot delete a room with active or future bookings.");
        }

        var deleted = await _roomRepository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogError("[RoomsController] Failed to delete room with ID {RoomId}", id);
            return StatusCode(500, "Could not delete room.");
        }

        return NoContent();
    }
}