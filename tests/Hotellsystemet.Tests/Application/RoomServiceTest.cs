using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.Tests.InfrastructureTestDoubles;

namespace Hotellsystemet.Tests.Application;

public class RoomServiceTest
{
  // Sätta `ActiveTo` (stänga rum):** Endast tillåtet om det inte finns någon aktiv `RoomToBooking` för detta `RoomId` med `ToDate > newActiveTo` (dvs. ingen bokning som pågår efter kl. 12:00 det datumet och framåt).

  //Happy flow när ingen roomtobooking existerar för detta roomid med todate< newactiveTo sätt ny activeto
  [Fact]
  public void DeactivateRoom_ReturnsTrue_When_No_RoomToBooking_Exists_After_Deactivation_Date()
  {
    //Arrange
    var roomToBookingRepo = new StubRoomToBookingRepository(
      roomToBookings:
      [
        new RoomToBooking(
          roomId: 1,
          bookingId: 1,
          fromDate: new DateOnly(2026, 3, 3),
          toDate: new DateOnly(2026, 3, 4)
        ),
      ]
    );

    var roomRepo = new StubRoomRepository(
      new Room(
        roomTypeId: 1,
        roomNr: "101",
        activeFrom: new DateOnly(2026, 3, 3),
        activeTo: new DateOnly(2026, 3, 4)
      )
    );

    var sut = new RoomService(roomToBookingRepository: roomToBookingRepo, roomRepository: roomRepo);

    //Act
    bool actual = sut.DeactivateRoom(roomId: 1, newActiveTo: new(2026, 3, 4));

    //Assert
    Assert.True(actual);
  }

  [Fact]
  public void DeactivateRoom_ShouldThrow_When_RoomToBooking_Exists_After_Deactivation_Date()
  {
    //Arrange
    var roomToBookingRepo = new StubRoomToBookingRepository(
      roomToBookings:
      [
        new RoomToBooking(
          roomId: 1,
          bookingId: 1,
          fromDate: new DateOnly(2026, 3, 3),
          toDate: new DateOnly(2026, 3, 4)
        ),
      ]
    );

    var roomRepo = new StubRoomRepository(
      new Room(
        roomTypeId: 1,
        roomNr: "101",
        activeFrom: new DateOnly(2026, 3, 3),
        activeTo: new DateOnly(2026, 3, 4)
      )
    );

    var sut = new RoomService(roomToBookingRepository: roomToBookingRepo, roomRepository: roomRepo);

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.DeactivateRoom(roomId: 1, newActiveTo: new DateOnly(2026, 3, 3))
    );
  }
}
