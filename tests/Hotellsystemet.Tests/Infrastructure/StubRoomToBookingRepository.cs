using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.Infrastructure;

public class StubRoomToBookingRepository(List<RoomToBooking> roomToBookings)
  : IRoomToBookingRepository
{
  private readonly List<RoomToBooking> _roomToBookings = roomToBookings;

  public List<RoomToBooking> GetActiveBookingsByRoomId(int roomId)
  {
    return _roomToBookings;
  }
}
