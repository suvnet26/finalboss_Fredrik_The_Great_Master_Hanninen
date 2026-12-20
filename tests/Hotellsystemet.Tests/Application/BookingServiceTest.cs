using Hotellsystemet.Application.DTOs;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.Tests.InfrastructureTestDoubles;

namespace Hotellsystemet.Tests.Application;

public class BookingServiceTest
{
  private readonly StubBookingRepository _bookingRepository = new([
    new Booking(
      firstName: "John",
      lastName: "Doe",
      phoneNumber: "0301232332",
      email: "johnDoe@example.com",
      isPaid: false,
      status: Status.Confirmed
    )
    {
      Id = 1,
    },
  ]);

  private readonly StubRoomRepository _roomRepository = new([
    new Room(roomTypeId: 1, roomNr: "101", activeFrom: new DateOnly(2026, 3, 3), activeTo: null)
    {
      Id = 1,
    },
  ]);

  private readonly StubRoomToBookingRepository _roomToBookingRepository = new([
    new RoomToBooking(
      roomId: 1,
      bookingId: 1,
      fromDate: new DateOnly(2026, 3, 3),
      toDate: new DateOnly(2026, 3, 4),
      priceAtBooking: 1200m
    )
    {
      Id = 1,
    },
  ]);

  private readonly StubRoomTypeRepository _roomTypeRepository = new([
    new RoomType(name: "Single", description: "Enkelrum", price: 1200m, capacity: 1) { Id = 1 },
  ]);

  //Happy flow
  [Fact]
  public void CreateBooking_ReturnsTrue_When_Room_Is_Available()
  {
    //Arrange
    var sut = new BookingService(
      roomRepository: _roomRepository,
      bookingRepository: _bookingRepository,
      roomToBookingRepository: _roomToBookingRepository,
      roomTypeRepository: _roomTypeRepository
    );

    CreateBookingRequest request = new(
      FirstName: "Jane",
      LastName: "Doe",
      PhoneNumber: "0301232332",
      Email: "janeDoe@example.com",
      RoomTypeId: 1,
      FromDate: new DateOnly(2026, 3, 4),
      ToDate: new DateOnly(2026, 3, 5)
    );

    //Act
    var actual = sut.CreateBooking(request);
    (string _, bool result) = actual;

    //Assert
    Assert.True(result);
  }

  // Ingen dubbelbokning:** Två aktiva `RoomToBooking` för samma `RoomId` får inte överlappa
  [Fact]
  public void CreateBooking_ShouldThrow_When_Room_Is_Already_Booked()
  {
    //Arrange
    var sut = new BookingService(
      bookingRepository: _bookingRepository,
      roomRepository: _roomRepository,
      roomToBookingRepository: _roomToBookingRepository,
      roomTypeRepository: _roomTypeRepository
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

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() => sut.CreateBooking(request));
  }

  [Fact]
  public void CreateBooking_ShouldThrow_When_RoomType_Does_Not_Exist()
  {
    //Arrange
    StubRoomTypeRepository emptyRoomTypeRepository = new([]);

    var sut = new BookingService(
      bookingRepository: _bookingRepository,
      roomRepository: _roomRepository,
      roomToBookingRepository: _roomToBookingRepository,
      roomTypeRepository: emptyRoomTypeRepository
    );

    var request = new CreateBookingRequest(
      FirstName: "Jane",
      LastName: "Doe",
      PhoneNumber: "0301232332",
      Email: "janeDoe@example.com",
      RoomTypeId: 1,
      FromDate: new DateOnly(2026, 3, 4),
      ToDate: new DateOnly(2026, 3, 5)
    );

    //Act & Assert
    Assert.Throws<ArgumentException>(() => sut.CreateBooking(request));
  }
}
