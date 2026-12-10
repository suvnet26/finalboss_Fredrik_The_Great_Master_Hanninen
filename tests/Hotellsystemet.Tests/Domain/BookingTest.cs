using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class BookingTest
{
  private const string ValidFirstName = "Anna";
  private const string ValidLastName = "Johansson";
  private const string ValidPhoneNumber = "0706625555";
  private const string ValidEmail = "example@example.se";
  private const decimal ValidTotalPrice = 2500m;
  private const bool ValidIsPaid = false;
  private const Status ValidStatus = Status.Confirmed;

  //framtida prisändringar på `RoomType` inte påverkar befintliga bokningar
  [Fact]
  public void Future_Price_Changes_On_RoomType_Shall_Not_Change_Already_Made_Bookings()
  {
    //Arrange
    RoomType roomType = new("Single", "Enkelrum", 1200m, 1);
    Booking booking = new(
      firstName: ValidFirstName,
      lastName: ValidLastName,
      phoneNumber: ValidPhoneNumber,
      email: ValidEmail,
      totalPrice: roomType.Price,
      isPaid: ValidIsPaid,
      status: ValidStatus
    );

    //Act
    roomType.UpdatePrice(1800m);
    //Assert
    Assert.Equal(1200m, booking.TotalPrice);
  }

  //TotalPrice` måste vara `>= 0
  [Fact]
  public void Constructor_ShouldThrow_When_TotalPrice_Is_Negative()
  {
    //Arrange
    decimal invalidTotalPrice = -0.9m;
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Booking(
        firstName: ValidFirstName,
        lastName: ValidLastName,
        phoneNumber: ValidPhoneNumber,
        email: ValidEmail,
        totalPrice: invalidTotalPrice,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("totalPrice", ex.ParamName);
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
        totalPrice: ValidTotalPrice,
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
        totalPrice: ValidTotalPrice,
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
        totalPrice: ValidTotalPrice,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("firstName", ex.ParamName);
  }

  //FirstName får inte vara tom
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
        totalPrice: ValidTotalPrice,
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
        totalPrice: ValidTotalPrice,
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
        totalPrice: ValidTotalPrice,
        isPaid: ValidIsPaid,
        status: ValidStatus
      )
    );
    Assert.Equal("lastName", ex.ParamName);
  }
}
