namespace Hotellsystemet.Tests.Domain;

using Hotellsystemet.Domain.Entities;

public class RoomTest
{
  private const int ValidRoomTypeId = 1;
  private const string ValidRoomNr = "101";
  private readonly DateOnly ValidActiveFrom = new(2026, 3, 3);

  //`ActiveFrom` måste vara ett giltigt datum
  [Fact]
  public void Constructor_ShouldThrow_When_ActiveFrom_Is_Default()
  {
    //Arrange
    DateOnly invalidDate = default;

    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Room(roomTypeId: ValidRoomTypeId, roomNr: ValidRoomNr, activeFrom: invalidDate)
    );
    Assert.Equal("activeFrom", ex.ParamName);
  }

  //`RoomNr` får inte vara tom (`!string.IsNullOrWhiteSpace(RoomNr)
  [Theory]
  [InlineData("")]
  [InlineData(" ")]
  [InlineData(null)]
  [InlineData("abc")]
  [InlineData("10.1")]
  [InlineData("$")]
  [InlineData("#")]
  public void Constructor_ShouldThrow_When_RoomNr_IsNullOrWhiteSpace(string? invalidRoomNr)
  {
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Room(roomTypeId: ValidRoomTypeId, roomNr: invalidRoomNr!, activeFrom: ValidActiveFrom)
    );

    Assert.Equal("roomNr", ex.ParamName);
  }
}
