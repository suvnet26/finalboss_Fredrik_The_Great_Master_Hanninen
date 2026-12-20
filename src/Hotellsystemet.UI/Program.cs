using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Infrastructure;

namespace Hotellsystemet.UI;

internal static class Program
{
  internal static void Main(string[] args)
  {
    if (args.Contains("--reset-db"))
    {
      DatabaseSeeder.ResetAndSeed();
    }

    IRoomToBookingRepository roomToBookingRepository = new RoomToBookingRepository();
    IRoomRepository roomRepository = new RoomRepository();
    IBookingRepository bookingRepository = new BookingRepository();
    IRoomTypeRepository roomTypeRepository = new RoomTypeRepository();

    BookingService bookingService = new(
      roomRepository: roomRepository,
      bookingRepository: bookingRepository,
      roomToBookingRepository: roomToBookingRepository,
      roomTypeRepository: roomTypeRepository
    );

    RoomService roomService = new(
      roomToBookingRepository: roomToBookingRepository,
      roomRepository: roomRepository
    );

    MainMenu mainMenu = new([new RoomManagementMenu(roomService, bookingService)]);

    mainMenu.Run();
  }
}
