using Hotellsystemet.Infrastructure;

namespace Hotellsystemet.UI;

internal static class Program
{
  internal static void Main()
  {
    DatabaseSeeder.Seed();
    MainMenu mainMenu = new();
    mainMenu.Run();
  }
}
