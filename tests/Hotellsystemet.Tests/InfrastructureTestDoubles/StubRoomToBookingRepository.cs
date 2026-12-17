using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubRoomToBookingRepository(List<RoomToBooking> roomToBookings)
  : IRoomToBookingRepository
{
  private readonly List<RoomToBooking> _roomToBookings = roomToBookings;

  public List<RoomToBooking> GetExistingBookingsByRoomsForSpecifikPeriod(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    return _roomToBookings;
  }

  public List<RoomToBooking> GetExistingBookingsByRoomId(int roomId)
  {
    return _roomToBookings;
  }
}
