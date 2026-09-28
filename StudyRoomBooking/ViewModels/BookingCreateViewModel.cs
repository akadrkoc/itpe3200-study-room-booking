using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.ViewModels;

public class BookingCreateViewModel : IValidatableObject
{
    public int RoomId { get; set;}

    [Required(ErrorMessage = "Please enter the course code.")]
    public string Subject { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your name.")]
    public string CreatedBy { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the start time.")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Please enter the end time.")]
    public DateTime EndTime { get; set; }



// Implement IValidatableObject to check if start time is before end time
  public IEnumerable<ValidationResult> Validate(ValidationContext validationContext){

    if (EndTime <= StartTime)
    {
      yield return new ValidationResult(
        "End time must be after start time.");
    }

  }

}