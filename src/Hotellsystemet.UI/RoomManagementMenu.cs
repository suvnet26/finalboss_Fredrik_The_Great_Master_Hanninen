using Hotellsystemet.UI.interfaces;
using Hotellsystemet.UI.Utils;

namespace Hotellsystemet.UI;

public class RoomManagementMenu : IMenuOption
{
  public string Title { get; } = "Rumshantering";

  public void Run()
  {
    while (true)
    {
      Console.Clear();
      Console.WriteLine("RUMSHANTERING:");
      Console.WriteLine("1: Boka Rum");

      int menuChoice = ConsoleInputReader.ReadIntRange();
      switch (menuChoice)
      {
        case 1:
          BookRoom();
          break;
      }
    }
  }

  private void BookRoom() { }
}
