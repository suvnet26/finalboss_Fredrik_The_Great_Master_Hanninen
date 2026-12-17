using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomTypeRepository
{
  public RoomType? GetRoomTypeByName(Status status);
}
