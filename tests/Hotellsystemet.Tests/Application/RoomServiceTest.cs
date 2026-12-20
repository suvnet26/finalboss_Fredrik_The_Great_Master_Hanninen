using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.Tests.InfrastructureTestDoubles;

namespace Hotellsystemet.Tests.Application;

public class RoomServiceTest
{
  private readonly StubRoomToBookingRepository _roomToBookingRepository = new(
    roomToBookings:
    [
      new RoomToBooking(
        roomId: 1,
        bookingId: 1,
        fromDate: new DateOnly(2026, 3, 3),
        toDate: new DateOnly(2026, 3, 4),
        priceAtBooking: 1200m
      ),
    ]
  );

  private readonly StubRoomRepository _roomRepository = new([
    new Room(
      roomTypeId: 1,
      roomNr: "101",
      activeFrom: new DateOnly(2026, 3, 3),
      activeTo: new DateOnly(2026, 3, 4)
    ),
  ]);

  private readonly string _roomNr = "101";
  private readonly int _newRoomTypeId = 2;
  private readonly DateOnly _newActiveFrom = new(2026, 3, 5);

  // Ändra rum (t.ex. byta `RoomTypeId`):** Befintlig `Room`-post ändras inte direkt. Den nuvarande versionen måste först ha ett `ActiveTo`, och en ny `Room`-post skapas med nytt `Id` och samma `RoomNr` så att historik, gamla priser och rumstyp bevaras.

  [Fact]
  public void UpdateRoom_ShouldThrow_When_NewActiveFrom_Is_Before_Old_ActiveTo()
  {
    //Arrange

    DateOnly newActiveFrom = new(2026, 3, 4);

    var sut = new RoomService(
      roomToBookingRepository: _roomToBookingRepository,
      roomRepository: _roomRepository
    );

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.UpdateRoom(roomNr: _roomNr, newRoomTypeId: _newRoomTypeId, newActiveFrom: newActiveFrom)
    );

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.UpdateRoom(
        roomNr: _roomNr,
        newRoomTypeId: _newRoomTypeId,
        newActiveFrom: new DateOnly(2026, 3, 2)
      )
    );
  }

  [Fact]
  public void UpdateRoom_ReturnsTrue_When_Old_Version_ActiveTo_Has_Value()
  {
    //Arrange
    var sut = new RoomService(
      roomToBookingRepository: _roomToBookingRepository,
      roomRepository: _roomRepository
    );

    //Act
    bool actual = sut.UpdateRoom(
      roomNr: _roomNr,
      newRoomTypeId: _newRoomTypeId,
      newActiveFrom: _newActiveFrom
    );

    //Assert
    Assert.True(actual);
  }

  [Fact]
  public void UpdateRoom_ShouldThrow_When_Old_Version_ActiveTo_Is_Null()
  { //Arrange
    var roomRepository = new StubRoomRepository([
      new Room(roomTypeId: 1, roomNr: "101", activeFrom: new DateOnly(2026, 3, 3), activeTo: null),
    ]);

    var sut = new RoomService(
      roomRepository: roomRepository,
      roomToBookingRepository: _roomToBookingRepository
    );

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.UpdateRoom(roomNr: _roomNr, newRoomTypeId: _newRoomTypeId, newActiveFrom: _newActiveFrom)
    );
  }

  //Happy flow när ingen roomtobooking existerar för detta roomid med todate< newactiveTo sätt ny activeto
  [Fact]
  public void DeactivateRoom_ReturnsTrue_When_No_RoomToBooking_Exists_After_Deactivation_Date()
  {
    //Arrange
    var sut = new RoomService(
      roomToBookingRepository: _roomToBookingRepository,
      roomRepository: _roomRepository
    );

    //Act
    bool actual = sut.DeactivateRoom(roomId: 1, newActiveTo: new(2026, 3, 4));

    //Assert
    Assert.True(actual);
  }

  // Sätta `ActiveTo` (stänga rum):** Endast tillåtet om det inte finns någon aktiv `RoomToBooking` för detta `RoomId` med `ToDate > newActiveTo` (dvs. ingen bokning som pågår efter kl. 12:00 det datumet och framåt).

  [Fact]
  public void DeactivateRoom_ShouldThrow_When_RoomToBooking_Exists_After_Deactivation_Date()
  {
    //Arrange
    var sut = new RoomService(
      roomToBookingRepository: _roomToBookingRepository,
      roomRepository: _roomRepository
    );

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.DeactivateRoom(roomId: 1, newActiveTo: new DateOnly(2026, 3, 3))
    );
  }
}
