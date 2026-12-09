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

  //FirstName får inte vara tom
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_When_FirstName_IsNullOrWhitespace(string? invalidName)
  {
    //Act & Assert
    Assert.Throws<ArgumentException>(() =>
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
  }

  //FirstName får inte vara tom
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_When_LastName_IsNullOrWhitespace(string? invalidName)
  {
    //Act & Assert
    Assert.Throws<ArgumentException>(() =>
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
  }

  //FirstName får inte innehålla siffror
  [Theory]
  [InlineData("1")]
  [InlineData("Anna1")]
  public void Constructor_ShouldThrow_When_FirstName_Include_Numbers(string invalidName)
  {
    //Act & Assert
    Assert.Throws<ArgumentException>(() =>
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
  }

  //LastName får inte innehålla siffror
  [Theory]
  [InlineData("1")]
  [InlineData("Anna1")]
  public void Constructor_ShouldThrow_When_LastName_Include_Numbers(string invalidName)
  {
    //Act & Assert
    Assert.Throws<ArgumentException>(() =>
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
  }
}
