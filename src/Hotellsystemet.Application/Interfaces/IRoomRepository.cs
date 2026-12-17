using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomRepository
{
  public List<Room> GetRoomByRoomTypeIdForSpecifikPeriod(
    int roomTypeId,
    DateOnly fromDate,
    DateOnly toDate
  );
  public bool DeactivateRoom(int roomId, DateOnly newActiveTo);
  public Room? GetRoomByRoomNumber(string roomNr);

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom);
}
