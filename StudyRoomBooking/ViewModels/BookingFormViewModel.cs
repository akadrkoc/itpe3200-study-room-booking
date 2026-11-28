using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace StudyRoomBooking.ViewModels;

// Used for both Create and Edit. Id is 0 when creating.
public class BookingFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please choose a room.")]
    [Display(Name = "Room")]
    public int? RoomId { get; set; }

    [Required(ErrorMessage = "Please enter the course code.")]
    [StringLength(20)]
    [Display(Name = "Course code")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe what the session is about.")]
    [StringLength(100)]
    [Display(Name = "Topic")]
    public string Topic { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Start time")]
    public DateTime StartTime { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "End time")]
    public DateTime EndTime { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    // Only for rendering the dropdown. Not posted back, and must be
    // repopulated by the controller when validation fails.
    public SelectList? AvailableRooms { get; set; }

    // Rules across fields or against the current time, so they cannot be
    // attributes on a single property. Same rules as the API (Subapp 2).
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime <= DateTime.Now)
        {
            yield return new ValidationResult(
                "Start time must be in the future.",
                new[] { nameof(StartTime) });
        }

        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "End time must be after start time.",
                new[] { nameof(EndTime) });
        }
    }
}