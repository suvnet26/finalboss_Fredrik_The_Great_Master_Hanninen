using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomToBookingRepository
{
  public List<RoomToBooking> GetExistingBookingsByRoomsForSpecifikPeriod(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  );
  public List<RoomToBooking> GetExistingBookingsByRoomId(int roomId);
}
