using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomToBookingRepository : IRoomToBookingRepository
{
  public List<RoomToBooking> GetActiveBookingsByRoomsForSpecifikDate(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    return [];
  }

  public List<RoomToBooking> GetActiveBookingsByRoomId(int roomId)
  {
    return [];
  }
}
