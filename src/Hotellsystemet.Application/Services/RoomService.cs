using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class RoomService
{
  public List<Room> FetchAvailableRooms(DateOnly fromDate, DateOnly toDate, int roomTypeId)
  {
    try
    {
      List<Room> rooms = [new Room(roomTypeId, "101", new DateOnly(2026, 01, 01))];

      return rooms;
    }
    catch
    {
      return [];
    }
  }
}
