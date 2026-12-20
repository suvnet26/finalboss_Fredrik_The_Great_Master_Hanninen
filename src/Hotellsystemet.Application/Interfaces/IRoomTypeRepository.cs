using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomTypeRepository
{
  public RoomType? GetById(int id);
  public RoomType? GetRoomTypeByName(Status status);
}
