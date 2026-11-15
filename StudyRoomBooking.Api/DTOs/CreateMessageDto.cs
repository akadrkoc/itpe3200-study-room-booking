using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Api.DTOs;

public class CreateMessageDto
{
    [Required]
    [StringLength(440)]
    public string Content { get; set; } = string.Empty;
}