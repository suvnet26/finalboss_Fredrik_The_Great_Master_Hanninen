using Hotellsystemet.Application.DTOs;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class BookingService(
  IRoomRepository roomRepository,
  IBookingRepository bookingRepository,
  IRoomToBookingRepository roomToBookingRepository
)
{
  private readonly IRoomRepository _roomRepository = roomRepository;
  private readonly IBookingRepository _bookingRepository = bookingRepository;
  private readonly IRoomToBookingRepository _roomToBookingRepository = roomToBookingRepository;

  public string CreateBooking(CreateBookingRequest request)
  { //systemet hämtar möjliga kandidater
    //lediga rum med roomTypeId för fromDate till ToDate
    List<Room> rooms = _roomRepository.GetRoomByRoomTypeIdForSpecifikDate(
      request.RoomTypeId,
      request.FromDate,
      request.ToDate
    );

    //systemet hämtar bokningar för rooms under visst datum
    List<RoomToBooking> roomToBookings =
      _roomToBookingRepository.GetActiveBookingsByRoomsForSpecifikDate(
        rooms,
        request.FromDate,
        request.ToDate
      );

    List<Room> computedRooms = [];

    foreach (Room room in rooms)
    {
      bool isBooked = roomToBookings.Any(roomToBooking =>
        roomToBooking.RoomId == room.Id
        && roomToBooking.FromDate < request.ToDate
        && roomToBooking.ToDate > request.FromDate
      );

      if (isBooked)
        continue;

      computedRooms.Add(room);
    }

    if (computedRooms.Count == 0)
      throw new InvalidOperationException(
        "Cannot reserve room. Room is already reserved for this period"
      );

    _bookingRepository.CreateBooking(computedRooms[0]);
    return $"Bokning tillhörande kund {request.FirstName} {request.LastName} har sparats";
  }
}
