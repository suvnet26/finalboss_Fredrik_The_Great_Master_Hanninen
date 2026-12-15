using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubRoomRepository(List<Room> rooms) : IRoomRepository
{
  private readonly List<Room> _rooms = rooms;

  public List<Room> GetRoomByRoomTypeIdForSpecifikPeriod(
    int roomTypeId,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    return _rooms;
  }

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  {
    return true;
  }

  public Room? GetRoomByRoomNumber(string roomNr)
  {
    return _rooms.Find((room) => room.RoomNr == roomNr);
  }

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom)
  {
    return true;
  }
}
