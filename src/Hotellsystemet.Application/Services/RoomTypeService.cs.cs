using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class RoomTypeService()
{
  public List<RoomType> FetchAllRoomTypes()
  {
    try
    {
      List<RoomType> roomTypes =
      [
        new RoomType(name: "Single", description: "", price: 20m, capacity: 1),
      ];
      return roomTypes;
    }
    catch
    {
      return [];
    }
  }
}
