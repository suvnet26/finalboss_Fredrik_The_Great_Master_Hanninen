namespace Hotellsystemet.Domain.Entities;

public class RoomToBooking(
  int bookingId,
  int roomId,
  DateOnly fromDate,
  DateOnly toDate,
  decimal priceAtBooking,
  DateTime? checkInDate = null,
  DateTime? checkOutDate = null
) : Entity
{
  public int BookingId { get; } = bookingId;
  public int RoomId { get; } = roomId;
  public DateOnly FromDate { get; } = ValidateFromDate(fromDate, toDate, nameof(fromDate));
  public DateOnly ToDate { get; } = toDate;
  public decimal PriceAtBooking { get; } =
    ValidatePriceAtBooking(priceAtBooking, nameof(priceAtBooking));
  public DateTime? CheckInDate { get; private set; } =
    ValidateCheckInDate(checkInDate, fromDate, nameof(checkInDate));
  public DateTime? CheckOutDate { get; private set; } =
    ValidateCheckOutDate(checkOutDate, toDate, nameof(checkOutDate));

  public int Nights => ToDate.DayNumber - FromDate.DayNumber;
  public decimal StayTotal => Nights * PriceAtBooking;

  public bool TryCheckOut(DateTime checkOutDate)
  {
    if (CheckInDate == null || CheckOutDate != null || CheckInDate >= checkOutDate)
    {
      return false;
    }

    ValidateCheckOutDate(checkOutDate, ToDate, nameof(checkOutDate));
    CheckOutDate = checkOutDate;
    return true;
  }

  public bool TryCheckIn(DateTime checkInDate)
  {
    if (CheckInDate != null)
    {
      return false;
    }

    ValidateCheckInDate(checkInDate, FromDate, nameof(checkInDate));
    CheckInDate = checkInDate;
    return true;
  }

  private static DateTime? ValidateCheckOutDate(
    DateTime? checkOutDate,
    DateOnly toDate,
    string paramName
  )
  {
    (int year, int month, int day) = toDate;
    if (
      checkOutDate != null
      && checkOutDate > new DateTime(year, month, day, 12, 00, 00, DateTimeKind.Local)
    )
    {
      throw new ArgumentException("Cannot check out after 12 booked date", paramName);
    }

    return checkOutDate;
  }

  private static DateTime? ValidateCheckInDate(
    DateTime? checkInDate,
    DateOnly fromDate,
    string paramName
  )
  {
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

  private static decimal ValidatePriceAtBooking(decimal priceAtBooking, string paramName)
  {
    if (priceAtBooking < 0)
    {
      throw new ArgumentException("Cannot be less than 0", paramName);
    }
    return priceAtBooking;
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
