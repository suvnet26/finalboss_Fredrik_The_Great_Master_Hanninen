using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomRepository
{
  public bool DeactivateRoom(int roomId, DateOnly newActiveTo);
}
