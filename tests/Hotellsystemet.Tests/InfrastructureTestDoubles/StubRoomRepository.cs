using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubRoomRepository(Room room) : IRoomRepository
{
  private readonly Room _room = room;

  public Room? GetById(int id)
  {
    return _room;
  }
}
