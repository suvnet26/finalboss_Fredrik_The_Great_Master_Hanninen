using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class BookingService
{
  public void CreateBooking(Booking booking)
  {
    try
    {
      Console.WriteLine(
        $"Bokning tillhörande kund {booking.FirstName} {booking.LastName} har sparats"
      );
    }
    catch { }
  }
}
