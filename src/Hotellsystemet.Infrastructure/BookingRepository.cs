using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class BookingRepository : IBookingRepository
{
  public (string, bool) CreateBooking(Room room)
  {
    return ("", false);
  }
}
