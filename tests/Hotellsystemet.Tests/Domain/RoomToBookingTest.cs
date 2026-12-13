using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class RoomToBookingTest
{
  private const int ValidBookingId = 1;
  private const int ValidRoomId = 1;
  private readonly DateOnly ValidFromDate = new(2026, 3, 3);
  private readonly DateOnly ValidToDate = new(2027, 12, 12);
  private readonly DateTime ValidCheckInDate = new(2026, 3, 3, 15, 00, 00, DateTimeKind.Local);
  private readonly DateTime ValidCheckOutDate = new(2027, 12, 12, 12, 00, 00, DateTimeKind.Local);

  //Utcheckning Kan bara sättas om  `CheckoutDate > CheckInDate`. Sätts till `DateTime.Now`.
  [Fact]
  public void TryCheckOut_ShouldReturn_False_When_CheckInDate_Is_Greater_Than_CheckOutDate()
  {
    //Arrange
    DateTime invalidCheckOutDate = new(2026, 3, 3, 15, 00, 00, DateTimeKind.Local);

    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: ValidFromDate,
      toDate: ValidToDate,
      checkInDate: ValidCheckInDate,
      checkOutDate: null
    );

    //Act
    bool actual = roomToBooking.TryCheckOut(invalidCheckOutDate);

    //Assert
    Assert.False(actual);
  }

  //Utcheckning Kan bara sättas om CheckoutDate == null`
  [Fact]
  public void TryCheckOut_ShouldReturn_False_When_CheckOutDate_Is_Not_Null()
  {
    //Arrange
    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: ValidFromDate,
      toDate: ValidToDate,
      checkInDate: ValidCheckInDate,
      checkOutDate: ValidCheckOutDate
    );

    //Act
    bool actual = roomToBooking.TryCheckOut(ValidCheckOutDate);

    //Assert
    Assert.False(actual);
  }

  //Utcheckning (`CheckoutDate`):** Kan bara sättas om `CheckInDate != null (måste ha en aktiv incheckning först)
  [Fact]
  public void TryCheckOut_ShouldReturn_False_When_CheckInDate_Is_Null()
  {
    //Arrange
    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: ValidFromDate,
      toDate: ValidToDate,
      checkInDate: null,
      checkOutDate: null
    );

    //Act
    bool actual = roomToBooking.TryCheckOut(ValidCheckOutDate);

    //Assert
    Assert.False(actual);
  }

  // Incheckning (`CheckInDate`):** Kan bara sättas om `CheckInDate == null` (en redan incheckad vistelse kan inte checkas in igen)
  [Fact]
  public void TryCheckIn_ShouldReturn_False_When_CheckInDate_Is_Not_Null()
  {
    //Arrange
    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: ValidFromDate,
      toDate: ValidToDate,
      checkInDate: ValidCheckInDate,
      checkOutDate: ValidCheckOutDate
    );

    //Act
    bool actual = roomToBooking.TryCheckIn(ValidCheckInDate);

    //Assert
    Assert.False(actual);
  }

  //Vistelsetider utcheckning senast `ToDate` kl. **12:00**.
  [Fact]
  public void Constructor_ShouldThrow_Check_Out_Is_Late()
  {
    //Arrange
    DateTime invalidCheckOutDate = new(2027, 12, 12, 12, 00, 01, DateTimeKind.Local);

    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new RoomToBooking(
        bookingId: ValidBookingId,
        roomId: ValidRoomId,
        fromDate: ValidFromDate,
        toDate: ValidToDate,
        checkInDate: ValidCheckInDate,
        checkOutDate: invalidCheckOutDate
      )
    );
    Assert.Equal("checkOutDate", ex.ParamName);
  }

  // Vistelsetider: incheckning från `FromDate` kl. **15:00**
  [Fact]
  public void Constructor_ShouldThrow_When_CheckIn_Is_Early()
  {
    //Arrange
    DateTime invalidCheckInDate = new(2026, 3, 3, 14, 59, 59, DateTimeKind.Local);

    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new RoomToBooking(
        bookingId: ValidBookingId,
        roomId: ValidRoomId,
        fromDate: ValidFromDate,
        toDate: ValidToDate,
        checkInDate: invalidCheckInDate,
        checkOutDate: ValidCheckOutDate
      )
    );
    Assert.Equal("checkInDate", ex.ParamName);
  }

  //Minst en natt fromDate<toDate
  [Fact]
  public void Constructor_Should_Throw_When_FromDate_Is_Greater_Than_ToDate()
  {
    //Arrange
    DateOnly InvalidToDate = new(2026, 2, 2);

    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new RoomToBooking(
        bookingId: ValidBookingId,
        roomId: ValidRoomId,
        fromDate: ValidFromDate,
        toDate: InvalidToDate,
        checkInDate: ValidCheckInDate,
        checkOutDate: ValidCheckOutDate
      )
    );
    Assert.Equal("fromDate", ex.ParamName);
  }
}
