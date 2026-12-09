using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Domain;

public class RoomTypeTest
{
  private const string ValidName = "Single";
  private const string ValidDescription = "Enkelrum";
  private const decimal ValidPrice = 1200m;
  private const int ValidCapacity = 1;

  //Namnet får inte vara tomt
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  public void Constructor_ShouldThrow_WhenNameIsNullOrWhitespace(string? invalidName)
  {
    //Act & Assert
    Assert.Throws<ArgumentException>(() =>
      new RoomType(
        name: invalidName,
        description: ValidDescription,
        price: ValidPrice,
        capacity: ValidCapacity
      )
    );
  }
}
