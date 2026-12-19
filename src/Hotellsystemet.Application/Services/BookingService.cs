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

  public (string, bool) CreateBooking(CreateBookingRequest request)
  {
    //systemet hämtar möjliga kandidater
    //lediga rum med roomTypeId för fromDate till ToDate
    List<Room> candidateRooms = _roomRepository.GetRoomByRoomTypeIdForSpecifikPeriod(
      request.RoomTypeId,
      request.FromDate,
      request.ToDate
    );

    //systemet hämtar bokningar för hämtade rum under viss period
    List<RoomToBooking> existingBookings =
      _roomToBookingRepository.GetExistingBookingsByRoomsForSpecifikPeriod(
        candidateRooms,
        request.FromDate,
        request.ToDate
      );

    List<Room> availableRooms = [];

    foreach (Room room in candidateRooms)
    {
      bool isBooked = existingBookings.Any(existingBooking =>
        existingBooking.RoomId == room.Id
        && existingBooking.FromDate < request.ToDate
        && existingBooking.ToDate > request.FromDate
      );

      if (isBooked)
        continue;

      availableRooms.Add(room);
    }

    if (availableRooms.Count == 0)
      throw new InvalidOperationException(
        $"Cannot reserve room. There is no available rooms of roomTypeId: {request.RoomTypeId}"
      );

    Booking booking = new(
      request.FirstName,
      request.LastName,
      request.PhoneNumber,
      request.Email,
      totalPrice: 0m,
      isPaid: false,
      status: Status.Confirmed
    );

    RoomToBooking roomToBooking = new(
      bookingId: booking.Id,
      roomId: availableRooms[0].Id,
      fromDate: request.FromDate,
      toDate: request.ToDate,
      checkInDate: null,
      checkOutDate: null
    );

    (string message, bool isCreated) = _bookingRepository.CreateBooking(booking, roomToBooking);

    return (message, isCreated);
  }
}
