namespace StudyRoomBooking.Services;

// Enum tels the controller the outcome of a join attempt so it knows what message to show the user.
public enum JoinResult
{
    Success,
    AlreadyJoined,
    BookingNotFound,
    BookingEnded,
    BookingFull,

    BookingFailed

} 