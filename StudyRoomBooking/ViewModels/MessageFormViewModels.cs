using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.ViewModels;

// Used both for writing a new message and for editing one.
// The character limit is a first estimate and can be adjusted after user feedback.
public class MessageFormViewModel
{
    // 0 when a new message is being written
    public int Id { get; set; }

    // The booking (session) the message belongs to
    public int BookingId { get; set; }

    [Required(ErrorMessage = "Please write a message.")]
    [StringLength(440, ErrorMessage = "A message can be at most 440 characters.")] //Needs to match the limit defined in the database, chainging here will not change the limit in the database.
    [Display(Name = "Message")]
    public string Content { get; set; } = string.Empty;
}