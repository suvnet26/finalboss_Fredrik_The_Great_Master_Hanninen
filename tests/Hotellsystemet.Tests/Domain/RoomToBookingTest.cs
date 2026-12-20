using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class RoomToBookingTest
{
  private const int ValidBookingId = 1;
  private const int ValidRoomId = 1;
  private const decimal ValidPriceAtBooking = 1200m;
  private readonly DateOnly ValidFromDate = new(2026, 3, 3);
  private readonly DateOnly ValidToDate = new(2027, 12, 12);
  private readonly DateTime ValidCheckInDate = new(2026, 3, 3, 15, 00, 00, DateTimeKind.Local);
  private readonly DateTime ValidCheckOutDate = new(2027, 12, 12, 12, 00, 00, DateTimeKind.Local);

  // Framtida prisändringar på `RoomType` ska inte påverka befintliga bokningar
  [Fact]
  public void Future_Price_Changes_On_RoomType_Shall_Not_Change_Already_Made_Bookings()
  {
    //Arrange
    RoomType roomType = new("Single", "Enkelrum", 1200m, 1);
    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: ValidFromDate,
      toDate: ValidToDate,
      priceAtBooking: roomType.Price
    );

    //Act
    roomType.UpdatePrice(1800m);

    //Assert
    Assert.Equal(1200m, roomToBooking.PriceAtBooking);
  }

  // PriceAtBooking måste vara >= 0
  [Fact]
  public void Constructor_ShouldThrow_When_PriceAtBooking_Is_Negative()
  {
    //Arrange
    decimal invalidPriceAtBooking = -0.9m;

    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new RoomToBooking(
        bookingId: ValidBookingId,
        roomId: ValidRoomId,
        fromDate: ValidFromDate,
        toDate: ValidToDate,
        priceAtBooking: invalidPriceAtBooking
      )
    );
    Assert.Equal("priceAtBooking", ex.ParamName);
  }

  // StayTotal = antal nätter * PriceAtBooking
  [Fact]
  public void StayTotal_ShouldReturn_Nights_Multiplied_By_PriceAtBooking()
  {
    //Arrange
    RoomToBooking roomToBooking = new(
      bookingId: ValidBookingId,
      roomId: ValidRoomId,
      fromDate: new DateOnly(2026, 3, 1),
      toDate: new DateOnly(2026, 3, 4),
      priceAtBooking: 1200m
    );

    //Assert
    Assert.Equal(3, roomToBooking.Nights);
    Assert.Equal(3600m, roomToBooking.StayTotal);
  }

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
      priceAtBooking: ValidPriceAtBooking,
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
      priceAtBooking: ValidPriceAtBooking,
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
      priceAtBooking: ValidPriceAtBooking,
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
      priceAtBooking: ValidPriceAtBooking,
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
        priceAtBooking: ValidPriceAtBooking,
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
        priceAtBooking: ValidPriceAtBooking,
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
        priceAtBooking: ValidPriceAtBooking,
        checkInDate: ValidCheckInDate,
        checkOutDate: ValidCheckOutDate
      )
    );
    Assert.Equal("fromDate", ex.ParamName);
  }
}
