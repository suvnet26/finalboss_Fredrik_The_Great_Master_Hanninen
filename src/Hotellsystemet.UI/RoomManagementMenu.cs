using Hotellsystemet.Domain.Entities;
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
          CreateNewBooking();
          break;
      }
    }
  }

  private void CreateNewBooking()
  {
    //välj period
    DateOnly fromDate = ConsoleInputReader.ReadDate("Checkin date");

    DateOnly toDate = ConsoleInputReader.ReadDate("Checkout date");

    //välj rumstyp _RoomTypeService
    // List<RoomType>roomTypes=_roomTypeService.FetchAllRoomTypes();
    // for (int i = 0; i < roomTypes; i++)
    // {
    //   Console.WriteLine($"{i + 1}: {roomTypes[i].Name}");
    // }

    int menuChoice = ConsoleInputReader.ReadIntRange();
    //lediga rum?

    //rummet hålls direkt och kan inte bokas av någon annan

    //kunduppgifter

    //spara bokning
  }
}
