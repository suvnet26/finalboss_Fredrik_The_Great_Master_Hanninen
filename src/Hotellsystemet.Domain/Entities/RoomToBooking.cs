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
  public DateOnly FromDate { get; } = ValidateFromDate(fromDate, toDate, nameof(fromDate));
  public DateOnly ToDate { get; } = toDate;
  public DateTime? CheckInDate { get; private set; } =
    ValidateCheckInDate(checkInDate, fromDate, nameof(checkInDate));
  public DateTime? CheckOutDate { get; private set; } = checkOutDate;

  private static DateTime? ValidateCheckInDate(
    DateTime? checkInDate,
    DateOnly fromDate,
    string paramName
  )
  { //checkindate >=1
    (int year, int month, int day) = fromDate;
    if (
      checkInDate != null
      && checkInDate < new DateTime(year, month, day, 15, 00, 00, DateTimeKind.Local)
    )
    {
      throw new ArgumentException("Cannot check in before 15:00 booked date", paramName);
    }
    return checkInDate;
  }

  private static DateOnly ValidateFromDate(DateOnly fromDate, DateOnly toDate, string paramName)
  {
    if (fromDate >= toDate)
    {
      throw new ArgumentException("Cannot be set to less than departure date(toDate)", paramName);
    }
    return fromDate;
  }
}
