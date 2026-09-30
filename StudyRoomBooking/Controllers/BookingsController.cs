using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudyRoomBooking.ViewModels;
using StudyRoomBooking.TemporaryData;
using StudyRoomBooking.Services;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Controllers;

public class BookingsController : Controller{


  public IActionResult Create(int roomId)
  {

    var viewModel = new BookingFormViewModel
   {
      RoomId = roomId,

      AvailableRooms = new SelectList(SampleRooms.All(), "Id", "Name")
   };
    

    return View(viewModel);
  }

  [HttpPost]
  public IActionResult Create(BookingFormViewModel viewModel)
  {

    if (!ModelState.IsValid){
       viewModel.AvailableRooms = new SelectList(SampleRooms.All(), "Id", "Name");
       return View(viewModel);
    }

    var room = SampleRooms.All().FirstOrDefault(r => r.Id == viewModel.RoomId);
    if (room is null)
    {
      return NotFound();
    }
    

    var bookingService = new BookingService();
    
    if(bookingService.HasOverlap(viewModel.RoomId, viewModel.StartTime, viewModel.EndTime, room.Bookings)){

      ModelState.AddModelError(string.Empty, "The selected time overlaps with an existing booking.");
      viewModel.AvailableRooms = new SelectList(SampleRooms.All(), "Id", "Name");
      return View(viewModel);

    }
    var newBooking = new Booking
    {
      RoomId = viewModel.RoomId,
      Subject = viewModel.Subject,
      Topic = viewModel.Topic,
      StartTime = viewModel.StartTime,
      EndTime = viewModel.EndTime,
      CreatedBy = viewModel.CreatedBy
    };
    room.Bookings.Add(newBooking);


    

    return RedirectToAction("Details", "Rooms", new { id = viewModel.RoomId });
    
  }

public IActionResult Index()
  {
    try{
    var allBookings = SampleRooms.All().SelectMany(r => r.Bookings).Where(b => b.StartTime >= DateTime.Today);
    allBookings = allBookings.OrderBy(b => b.StartTime);

    var viewModel = allBookings.Select(b => new BookingListItemViewModel
    {
      Id = b.Id,
      RoomName = SampleRooms.All().First(r => r.Id == b.RoomId).Name,
      Subject = b.Subject,
      Topic = b.Topic,
      StartTime = b.StartTime,
      EndTime = b.EndTime,
      CreatedBy = b.CreatedBy


    }).ToList();
    return View(viewModel);
    }
    catch (Exception ex)
    {
     ViewData["ErrorMessage"] = "Could not load bookings. Please try again";
     return View(new List<BookingListItemViewModel>());
    }
    
  
  }
  
}

