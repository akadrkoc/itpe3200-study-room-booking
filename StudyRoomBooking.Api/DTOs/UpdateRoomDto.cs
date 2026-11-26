using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Api.DTOs;

public class UpdateRoomDto
{
    [Required (ErrorMessage = "Please enter a name for the room.")]
    [StringLength(50, ErrorMessage = "The name can be at most 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter where the room is.")]
    [StringLength(100, ErrorMessage = "The location can be at most 100 characters.")]
    public string Location { get; set; } = string.Empty;

    [Required (ErrorMessage = "Please enter the number of seats.")]
    [Range(1, 50, ErrorMessage = "Capacity must be between 1 and 50."   )]
    public int? Capacity { get; set; }
}