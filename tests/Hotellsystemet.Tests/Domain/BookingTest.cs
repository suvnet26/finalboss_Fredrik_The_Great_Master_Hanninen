using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class BookingTest
{
  private const string ValidFirstName = "Anna";
  private const string ValidLastName = "Johansson";
  private const string ValidPhoneNumber = "0706625555";
  private const string ValidEmail = "example@example.se";
  private const bool ValidIsPaid = false;
  private const Status ValidStatus = Status.Confirmed;

  // TotalPrice härleds från ingående RoomToBooking-rader
  [Fact]
  public void CalculateTotalPrice_ShouldSum_StayTotal_For_All_Stays()
  {
    //Arrange
    List<RoomToBooking> stays =
    [
      new RoomToBooking(
        bookingId: 1,
        roomId: 1,
        fromDate: new DateOnly(2026, 3, 1),
        toDate: new DateOnly(2026, 3, 3),
        priceAtBooking: 1200m
      ),
      new RoomToBooking(
        bookingId: 1,
        roomId: 2,
        fromDate: new DateOnly(2026, 3, 1),
        toDate: new DateOnly(2026, 3, 2),
        priceAtBooking: 1800m
      ),
    ];

    //Act
    decimal actual = Booking.CalculateTotalPrice(stays);

    //Assert
    Assert.Equal(4200m, actual);
  }

  //Email måste ha rätt format
  [Theory]
  [InlineData("Anna.email.com")]
  [InlineData("plainAdress")]
  [InlineData("@example.com")]
  [InlineData("@anna.example.com")]
  [InlineData("@anna@example.com")]
  [InlineData("anna@@example.com")]
  [InlineData("anna@ example.com")]
  [InlineData("anna@")]
  [InlineData("anna@example")]
  public void Constructor_ShouldThrow_When_Email_Has_Wrong_Format(string invalidEmail)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: ValidFirstName,
        lastName: ValidLastName,
        phoneNumber: ValidPhoneNumber,
        email: invalidEmail,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("email", ex.ParamName);
  }

  //Email får inte vara tom
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_When_Email_IsNullOrWhitespace(string? invalidEmail)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: ValidFirstName,
        lastName: ValidLastName,
        phoneNumber: ValidPhoneNumber,
        email: invalidEmail!,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("email", ex.ParamName);
  }

  //FirstName får inte vara tom
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_When_FirstName_IsNullOrWhitespace(string? invalidName)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: invalidName!,
        lastName: ValidLastName,
        phoneNumber: ValidPhoneNumber,
        email: ValidEmail,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("firstName", ex.ParamName);
  }

  //LastName får inte vara tom
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_When_LastName_IsNullOrWhitespace(string? invalidName)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: ValidFirstName,
        lastName: invalidName!,
        phoneNumber: ValidPhoneNumber,
        email: ValidEmail,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("lastName", ex.ParamName);
  }

  //FirstName får inte innehålla siffror
  [Theory]
  [InlineData("1")]
  [InlineData("Anna1")]
  public void Constructor_ShouldThrow_When_FirstName_Include_Numbers(string invalidName)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: invalidName,
        lastName: ValidLastName,
        phoneNumber: ValidPhoneNumber,
        email: ValidEmail,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("firstName", ex.ParamName);
  }

  //LastName får inte innehålla siffror
  [Theory]
  [InlineData("1")]
  [InlineData("Anna1")]
  public void Constructor_ShouldThrow_When_LastName_Include_Numbers(string invalidName)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: ValidFirstName,
        lastName: invalidName,
        phoneNumber: ValidPhoneNumber,
        email: ValidEmail,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("lastName", ex.ParamName);
  }
}
