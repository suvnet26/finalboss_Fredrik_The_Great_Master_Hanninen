using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomToBookingRepository : IRoomToBookingRepository
{
  public List<RoomToBooking> GetExistingBookingsByRoomsForSpecifikPeriod(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    return [];
  }

  public List<RoomToBooking> GetExistingBookingsByRoomId(int roomId)
  {
    return [];
  }
}
