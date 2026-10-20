using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.ViewModels;

// Used by both the Create and Edit forms for rooms.
// The limits below can be adjusted after user feedback.
public class RoomFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a name for the room.")]
    [StringLength(50, ErrorMessage = "The name can be at most 50 characters.")]
    [Display(Name = "Room name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter where the room is.")]
    [StringLength(100, ErrorMessage = "The location can be at most 100 characters.")]
    public string Location { get; set; } = string.Empty;

    //Triggers when the field is left empty
    [Required(ErrorMessage = "Please enter the number of seats.")]
    [Range(1, 50, ErrorMessage = "Capacity must be between 1 and 50.")]
    public int? Capacity { get; set; }
}