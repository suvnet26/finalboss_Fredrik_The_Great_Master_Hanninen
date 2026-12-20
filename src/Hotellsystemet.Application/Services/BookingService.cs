using Hotellsystemet.Application.DTOs;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class BookingService(
  IRoomRepository roomRepository,
  IBookingRepository bookingRepository,
  IRoomToBookingRepository roomToBookingRepository,
  IRoomTypeRepository roomTypeRepository
)
{
  private readonly IRoomRepository _roomRepository = roomRepository;
  private readonly IBookingRepository _bookingRepository = bookingRepository;
  private readonly IRoomToBookingRepository _roomToBookingRepository = roomToBookingRepository;
  private readonly IRoomTypeRepository _roomTypeRepository = roomTypeRepository;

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

    Room selectedRoom = availableRooms[0];

    RoomType roomType =
      _roomTypeRepository.GetById(request.RoomTypeId)
      ?? throw new ArgumentException($"RoomType with id {request.RoomTypeId} could not be found");

    Booking booking = new(
      request.FirstName,
      request.LastName,
      request.PhoneNumber,
      request.Email,
      isPaid: false,
      status: Status.Confirmed
    )
    {
      CreatedAt = DateTime.Now,
    };

    RoomToBooking roomToBooking = new(
      bookingId: booking.Id,
      roomId: selectedRoom.Id,
      fromDate: request.FromDate,
      toDate: request.ToDate,
      priceAtBooking: roomType.Price,
      checkInDate: null,
      checkOutDate: null
    );

    (int bookingId, bool isCreated) = _bookingRepository.CreateBooking(booking, roomToBooking);

    string message =
      $"Bokning {bookingId}, rumsnummer: {selectedRoom.RoomNr} skapad: {booking.CreatedAt}\n{booking.FirstName} {booking.LastName} med incheckningsdatum: {roomToBooking.FromDate} och utcheckningsdatum: {roomToBooking.ToDate} (totalt {roomToBooking.StayTotal:N0} KR) har sparats!";

    return (message, isCreated);
  }
}
