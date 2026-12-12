namespace Hotellsystemet.Tests.Domain;

using Hotellsystemet.Domain.Entities;

public class RoomTest
{
  private const int ValidRoomTypeId = 1;
  private const string ValidRoomNr = "101";
  private readonly DateOnly ValidActiveFrom = new(2026, 3, 3);
  private readonly DateOnly? ValidActiveTo = new(2027, 12, 12);

  //Happy path för IsActiveForPeriod
  [Fact]
  public void IsActiveForPeriod_ShouldReturn_True_When_ToDate_Is_Smaller_Than_ActiveTo_And_FromDate_Is_Greater_Than_Active_From()
  {
    //Arrange
    Room room = new(
      roomTypeId: ValidRoomTypeId,
      roomNr: ValidRoomNr,
      activeFrom: ValidActiveFrom,
      activeTo: ValidActiveTo
    );

    //Act
    bool actual = room.IsActiveForPeriod(new(2026, 3, 3), new(2027, 12, 12));

    //Assert
    Assert.True(actual);
  }

  //   Rummets aktiva slutdatum måste vara högre än toDate
  [Fact]
  public void IsActiveForPeriod_ShouldReturn_False_When_ToDate_Is_Greater_Than_ActiveTo()
  {
    //Arrange
    Room room = new(
      roomTypeId: ValidRoomTypeId,
      roomNr: ValidRoomNr,
      activeFrom: ValidActiveFrom,
      activeTo: ValidActiveTo
    );

    //Act
    bool actual = room.IsActiveForPeriod(new(2026, 3, 3), new(2027, 12, 13));

    //Assert
    Assert.False(actual);
  }

  // Rummet är bokningsbart för en period `[fromDate, toDate]` endast om:
  // fromDate >= ActiveFrom
  [Fact]
  public void IsActiveForPeriod_ShouldReturn_False_When_FromDate_Is_Less_Than_ActiveFrom()
  {
    //Arrange
    Room room = new(
      roomTypeId: ValidRoomTypeId,
      roomNr: ValidRoomNr,
      activeFrom: ValidActiveFrom,
      activeTo: ValidActiveTo
    );
    //Act
    bool actual = room.IsActiveForPeriod(new(2026, 3, 2), new(2027, 12, 12));

    //Assert
    Assert.False(actual);
  }

  //Om `ActiveTo` har värde måste `ActiveTo >= ActiveFrom`.
  [Fact]
  public void Constructor_ShouldThrow_When_ActiveTo_Is_Less_Than_ActiveFrom()
  {
    //Arrange
    DateOnly invalidDate = new(2026, 3, 2);
    //Act & Assert
    ArgumentException ex = Assert.Throws<ArgumentException>(() =>
      new Room(
        roomTypeId: ValidRoomTypeId,
        roomNr: ValidRoomNr,
        activeFrom: ValidActiveFrom,
        activeTo: invalidDate
      )
    );
    Assert.Equal("activeTo", ex.ParamName);
  }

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
