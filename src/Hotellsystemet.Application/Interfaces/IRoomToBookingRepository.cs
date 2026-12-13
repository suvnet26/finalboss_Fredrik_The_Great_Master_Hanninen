using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IRoomToBookingRepository
{
  public List<RoomToBooking> GetActiveBookingsByRoomId(int roomId);
}
