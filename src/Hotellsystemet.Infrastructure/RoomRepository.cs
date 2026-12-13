using Hotellsystemet.Application.Interfaces;

namespace Hotellsystemet.Infrastructure;

public class RoomRepository : IRoomRepository
{
  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  {
    return true;
  }
}
