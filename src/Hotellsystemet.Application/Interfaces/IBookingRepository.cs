using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Application.Interfaces;

public interface IBookingRepository
{
  public (int, bool) CreateBooking(Booking booking, RoomToBooking roomToBooking);
}
