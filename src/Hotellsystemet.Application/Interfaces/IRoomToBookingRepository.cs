using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomToBookingRepository
{
  public List<RoomToBooking> GetActiveBookingsByRoomsForSpecifikDate(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  );
  public List<RoomToBooking> GetActiveBookingsByRoomId(int roomId);
}
