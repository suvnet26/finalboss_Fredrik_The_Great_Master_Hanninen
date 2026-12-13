using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class RoomToBookingService(
  IRoomRepository roomRepository,
  IRoomToBookingRepository roomToBookingRepository
)
{
  private readonly IRoomRepository _roomRepository = roomRepository;
  private readonly IRoomToBookingRepository _roomToBookingRepository = roomToBookingRepository;

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  { //roomToBooking toDate>newActiveTpo
    List<RoomToBooking> roomToBookings = _roomToBookingRepository.GetActiveBookingsByRoomId(roomId);
    for (int i = 0; i < roomToBookings.Count; i++)
    {
      if (roomToBookings[i].ToDate > newActiveTo)
      {
        throw new InvalidOperationException("Cannot deactivate a room which has future bookings");
      }
    }

    return true;
  }
}
