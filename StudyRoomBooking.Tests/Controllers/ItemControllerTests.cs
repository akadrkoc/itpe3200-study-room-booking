
    using NSubstitute;
    using StudyRoomBooking.Models;
    using StudyRoomBooking.Services;
    using StudyRoomBooking.Data.Repositories;



    namespace StudyRoomBooking.Tests.Services
    {
        public class BookingServiceTests
        {
            [Fact]
            public async Task JoinBookingAsync_WhenSpaceAvailable_ReturnsSuccess()
            {
                var booking = new Booking
                {
                    Id = 1,
                    EndTime = DateTime.Now.AddHours(2),
                    Room = new Room { Capacity = 5}
                };

                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.GetByIdAsync(1).Returns(booking);
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns(false);
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>());
                mockParticipationRepository.JoinAsync(Arg.Any<int>(), Arg.Any<string>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.Success, result);

            }    
        }
    }