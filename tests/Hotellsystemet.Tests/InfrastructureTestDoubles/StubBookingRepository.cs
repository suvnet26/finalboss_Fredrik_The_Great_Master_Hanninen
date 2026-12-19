using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Tests.InfrastructureTestDoubles;

public class StubBookingRepository(List<Booking> bookings) : IBookingRepository
{
  private readonly List<Booking> _bookings = bookings;

  public (string, bool) CreateBooking(Booking booking, RoomToBooking roomToBooking)
  {
    return ("", true);
  }
}
