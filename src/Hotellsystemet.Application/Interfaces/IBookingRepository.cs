using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IBookingRepository
{
  public (string, bool) CreateBooking(Booking booking, RoomToBooking roomToBooking);
}
