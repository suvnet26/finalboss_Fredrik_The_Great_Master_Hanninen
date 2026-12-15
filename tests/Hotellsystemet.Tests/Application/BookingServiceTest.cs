using Hotellsystemet.Application.DTOs;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.Tests.InfrastructureTestDoubles;

namespace Hotellsystemet.Tests.Application;

public class BookingServiceTest
{
  // Ingen dubbelbokning:** Två aktiva `RoomToBooking` för samma `RoomId` får inte överlappa
  [Fact]
  public void CreateBooking_ShouldThrow_When_Room_Is_Already_Booked()
  { //Arrange
    var bookingRepository = new StubBookingRepository([
      new Booking(
        firstName: "John",
        lastName: "Doe",
        phoneNumber: "0301232332",
        email: "johnDoe@example.com",
        totalPrice: 1200m,
        isPaid: false,
        status: Status.Confirmed
      )
      {
        Id = 1,
      },
    ]);

    //Skapa rumrepository för att kunna jämföra rumsId
    var roomRepository = new StubRoomRepository([
      new Room(roomTypeId: 1, roomNr: "101", activeFrom: new DateOnly(2026, 3, 3), activeTo: null)
      {
        Id = 1,
      },
    ]);

    var roomToBookingRepository = new StubRoomToBookingRepository([
      new RoomToBooking(
        roomId: 1,
        bookingId: 1,
        fromDate: new DateOnly(2026, 3, 3),
        toDate: new DateOnly(2026, 3, 4)
      )
      {
        Id = 1,
      },
    ]);

    var sut = new BookingService(
      bookingRepository: bookingRepository,
      roomRepository: roomRepository,
      roomToBookingRepository: roomToBookingRepository
    );

    var request = new CreateBookingRequest(
      FirstName: "Jane",
      LastName: "Doe",
      PhoneNumber: "0301232332",
      Email: "janeDoe@example.com",
      RoomTypeId: 1,
      FromDate: new DateOnly(2026, 3, 3),
      ToDate: new DateOnly(2026, 3, 4)
    );

    // i roomtobooking skapas en koppling mellan ett rum och en bokning.
    //Skapa en bokning med rumsId 1 för datum 3
    //Skapa en bokning med rumsId 1 för datum 3
    //Act & Assert
    Assert.Throws<InvalidOperationException>(() => sut.CreateBooking(request));
  }
}
