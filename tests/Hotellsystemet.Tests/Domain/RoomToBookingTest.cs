using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class RoomToBookingTest
{
  private const int ValidBookingId = 1;
  private const int ValidRoomId = 1;
  private readonly DateOnly ValidFromDate = new(2026, 3, 3);
  private readonly DateOnly ValidToDate = new(2027, 12, 12);
  private readonly DateTime CheckInDate = new(2026, 3, 3, 15, 00, 00, DateTimeKind.Local);
  private readonly DateTime CheckOutDate = new(2027, 12, 12, 12, 00, 00, DateTimeKind.Local);

  // Vistelsetider: incheckning från `FromDate` kl. **15:00**, utcheckning senast `ToDate` kl. **12:00**.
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
        checkOutDate: CheckOutDate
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
        checkInDate: CheckInDate,
        checkOutDate: CheckOutDate
      )
    );
    Assert.Equal("fromDate", ex.ParamName);
  }
}
