using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Services;

public class BookingService
{
  public void CreateBooking(Booking booking)
  {
    Console.WriteLine(
      $"Bokning tillhörande kund {booking.FirstName} {booking.LastName} har sparats"
    );
  }
}
