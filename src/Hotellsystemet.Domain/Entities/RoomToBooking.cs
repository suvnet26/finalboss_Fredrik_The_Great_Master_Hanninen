namespace Hotellsystemet.Domain.Entities;

public class RoomToBooking(
  int bookingId,
  int roomId,
  DateOnly fromDate,
  DateOnly toDate,
  DateTime? checkInDate = null,
  DateTime? checkOutDate = null
) : Entity
{
  public int BookingId { get; } = bookingId;
  public int RoomId { get; } = roomId;
  public DateOnly FromDate { get; } = fromDate;
  public DateOnly ToDate { get; } = toDate;
  public DateTime? CheckInDate { get; private set; } = checkInDate;
  public DateTime? CheckOutDate { get; private set; } = checkOutDate;
}
