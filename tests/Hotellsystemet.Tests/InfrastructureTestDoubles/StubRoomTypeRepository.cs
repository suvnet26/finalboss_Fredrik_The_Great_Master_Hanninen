using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubRoomTypeRepository(List<RoomType> roomTypes) : IRoomTypeRepository
{
  private readonly List<RoomType> _roomTypes = roomTypes;

  public RoomType? GetById(int id)
  {
    return _roomTypes.Find(roomType => roomType.Id == id);
  }

  public RoomType? GetRoomTypeByName(Status status)
  {
    return null;
  }
}
