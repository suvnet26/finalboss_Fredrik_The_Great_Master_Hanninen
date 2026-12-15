using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomRepository : IRoomRepository
{
  public List<Room> GetRoomByRoomTypeIdForSpecifikPeriod(
    int roomTypeId,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    return [];
  }

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  {
    return true;
  }

  public Room? GetRoomByRoomNumber(string roomNr)
  {
    return null;
  }

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom)
  {
    return true;
  }
}
