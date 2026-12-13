using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.Tests.InfrastructureTestDoubles;

namespace Hotellsystemet.Tests.Application;

public class RoomServiceTest
{
  // Sätta `ActiveTo` (stänga rum):** Endast tillåtet om det inte finns någon aktiv `RoomToBooking` för detta `RoomId` med `ToDate > newActiveTo` (dvs. ingen bokning som pågår efter kl. 12:00 det datumet och framåt).
  [Fact]
  public void Test1()
  { //skapa stub för roomrepo och spara i en variabel
    //Arrange

    //Skapa stubobjekt för roomtobooking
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

    var sut = new RoomService(roomToBookingRepository: roomToBookingRepo);

    //Act & Assert
    Assert.Throws<InvalidOperationException>(() =>
      sut.DeactivateRoom(roomId: 1, newActiveTo: new DateOnly(2026, 3, 3))
    );
  }
}
