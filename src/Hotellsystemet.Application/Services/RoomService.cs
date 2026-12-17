using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class RoomService(
  IRoomToBookingRepository roomToBookingRepository,
  IRoomRepository roomRepository
)
{
  private readonly IRoomToBookingRepository _roomToBookingRepository = roomToBookingRepository;
  private readonly IRoomRepository _roomRepository = roomRepository;

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom)
  {
    Room oldRoom =
      _roomRepository.GetRoomByRoomNumber(roomNr)
      ?? throw new ArgumentException($"room: {roomNr} could not be found");

    if (oldRoom.ActiveTo == null || oldRoom.ActiveTo >= newActiveFrom)
      throw new InvalidOperationException("Cannot update room which is still in service");

    return _roomRepository.UpdateRoom(roomNr, newRoomTypeId, newActiveFrom);
  }

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  { //roomToBooking toDate>newActiveTpo
    List<RoomToBooking> roomToBookings = _roomToBookingRepository.GetExistingBookingsByRoomId(roomId);
    for (int i = 0; i < roomToBookings.Count; i++)
    {
      if (roomToBookings[i].ToDate > newActiveTo)
      {
        throw new InvalidOperationException("Cannot deactivate a room which has future bookings");
      }
    }
    //sätt ny activto på room med id

    return _roomRepository.DeactivateRoom(roomId, newActiveTo);
  }

  public List<Room> FetchAvailableRooms(DateOnly fromDate, DateOnly toDate, int roomTypeId)
  {
    try
    {
      List<Room> rooms =
      [
        new Room(roomTypeId, "101", new DateOnly(2026, 01, 01)),
        new Room(roomTypeId, "102", new DateOnly(2026, 01, 01)),
      ];

      return rooms;
    }
    catch
    {
      return [];
    }
  }
}
