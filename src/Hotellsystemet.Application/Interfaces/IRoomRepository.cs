using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomRepository
{
  public Room? GetById(int id);
}
