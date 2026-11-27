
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

             [Fact]
            public async Task JoinBookingAsync_WhenSuccessful_RegistersParticipation()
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
                await mockParticipationRepository.Received(1).JoinAsync(1, "user1");

            }    

             [Fact]
            public async Task JoinBookingAsync_WhenOthersAlreadyJoined_ReturnsSuccess()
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
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>{
                    new Participation { BookingId = 1, UserId = "user2" },
                    new Participation { BookingId = 1, UserId = "user3" },
                    new Participation { BookingId = 1, UserId = "user4" }
                });
                mockParticipationRepository.JoinAsync(Arg.Any<int>(), Arg.Any<string>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.Success, result);
                
            }    

            [Fact]
            public async Task JoinBookingAsync_WhenOneSlotAvailable_ReturnsSuccess()
            {
                var booking = new Booking
                {
                    Id = 1,
                    EndTime = DateTime.Now.AddHours(2),
                    Room = new Room { Capacity = 2}
                };

                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.GetByIdAsync(1).Returns(booking);
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns(false);
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>{
                    new Participation { BookingId = 1, UserId = "user2" }
                });
                mockParticipationRepository.JoinAsync(Arg.Any<int>(), Arg.Any<string>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.Success, result);

            }    

             [Fact]
            public async Task LeaveBookingAsync_WhenParticipating_ReturnsSuccess()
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
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns(true);
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>{
                    new Participation { BookingId = 1, UserId = "user1" }
                });
                mockParticipationRepository.LeaveAsync(Arg.Any<int>(), Arg.Any<string>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.LeaveBookingAsync(1, "user1");

                // Assert
                Assert.True(result);

            }

            [Fact]
            public async Task HasOverlapAsync_WhenNoOverlap_ReturnsFalse()
            {
                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.HasOverlapAsync(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<DateTime>(), Arg.Any<int?>()).Returns(false);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.HasOverlapAsync(1, DateTime.Now, DateTime.Now.AddHours(1), null);

                // Assert
                Assert.False(result);

            }    

             [Fact]
            public async Task HasOverlapAsync_WhenOverlap_ReturnsTrue()
            {
                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.HasOverlapAsync(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<DateTime>(), Arg.Any<int?>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.HasOverlapAsync(1, DateTime.Now, DateTime.Now.AddHours(1), null);

                // Assert
                Assert.True(result);

            }    

            [Fact]
            public async Task HasOverlapAsync_WhenEditing_ReturnsTrue()
            {
                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();
            
                // Act
                var service = new BookingService(mockBookingRepository, mockParticipationRepository);
                await service.HasOverlapAsync(1, DateTime.Now, DateTime.Now.AddHours(1), 5);

                // Assert
                await mockBookingRepository.Received(1).HasOverlapAsync(1 , Arg.Any<DateTime>(), Arg.Any<DateTime>(), 5);   
            }

            [Fact]
            public async Task JoinBookingAsync_WhenBookingMissing_ReturnsBookingNotFound()
            {

                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.GetByIdAsync(1).Returns((Booking?)null);
                

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.BookingNotFound, result);

            }

            [Fact]
            public async Task JoinBookingAsync_WhenBookingEnded_ReturnsBookingEnded()
            {
                var booking = new Booking
                {
                    Id = 1,
                    EndTime = DateTime.Now.AddHours(-1), // Set end time in the past
                    Room = new Room { Capacity = 5}
                };

                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.GetByIdAsync(1).Returns(booking);
                

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.BookingEnded, result);

            }

            [Fact]
            public async Task JoinBookingAsync_WhenAlreadyParticipating_ReturnsAlreadyJoined()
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
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns(true);
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>());
                mockParticipationRepository.JoinAsync(Arg.Any<int>(), Arg.Any<string>()).Returns(true);

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.AlreadyJoined, result);

            }

            [Fact]
            public async Task JoinBookingAsync_WhenRoomFull_ReturnsBookingFull()
            {
                var booking = new Booking
                {
                    Id = 1,
                    EndTime = DateTime.Now.AddHours(2),
                    Room = new Room { Capacity = 1}
                };

                var mockBookingRepository = Substitute.For<IBookingRepository>();
                var mockParticipationRepository = Substitute.For<IParticipationRepository>();

                mockBookingRepository.GetByIdAsync(1).Returns(booking);
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns(false);
                mockParticipationRepository.GetByBookingAsync(1).Returns(new List<Participation>{
                    new Participation { BookingId = 1, UserId = "user2" }
                });

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.BookingFull, result);

            }

            [Fact]
            public async Task JoinBookingAsync_WhenParticipationCheckFails_ReturnsBookingFailed()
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
                mockParticipationRepository.IsParticipatingAsync(1, "user1").Returns((bool?)null); // Simulate failure in participation check
               
                

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.JoinBookingAsync(1, "user1");

                // Assert
                Assert.Equal(JoinResult.BookingFailed, result);

            }

            [Fact]
            public async Task LeaveBookingAsync_WhenNotParticipating_ReturnsFalse()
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
                

                var service = new BookingService(mockBookingRepository, mockParticipationRepository);

                // Act
                var result = await service.LeaveBookingAsync(1, "user1");

                // Assert
                Assert.False(result);

            }
            

           
           
        }
    }