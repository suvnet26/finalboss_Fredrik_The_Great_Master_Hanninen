using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Infrastructure;

namespace Hotellsystemet.UI;

internal static class Program
{
  internal static void Main()
  {
    DatabaseSeeder.Seed();
    IRoomToBookingRepository roomToBookingRepository = new RoomToBookingRepository();
    RoomService roomService = new(roomToBookingRepository);

    MainMenu mainMenu = new([new RoomManagementMenu(roomService)]);
    mainMenu.Run();
  }
}
