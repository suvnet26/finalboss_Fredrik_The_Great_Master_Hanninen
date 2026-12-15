using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubRoomRepository(Room room) : IRoomRepository
{
  private readonly Room _room = room;

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  {
    return true;
  }

  public Room? GetRoomByRoomNumber(string roomNr)
  {
    return _room;
  }

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom)
  {
    return true;
  }
}
