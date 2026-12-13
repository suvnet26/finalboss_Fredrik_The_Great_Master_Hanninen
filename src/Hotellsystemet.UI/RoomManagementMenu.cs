using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.UI.interfaces;
using Hotellsystemet.UI.Utils;

namespace Hotellsystemet.UI;

public class RoomManagementMenu(RoomService roomService) : IMenuOption
{
  public string Title { get; } = "Rumshantering";

  private readonly RoomTypeService _roomTypeService = new();
  private readonly RoomService _roomService = roomService;
  private readonly BookingService _bookingService = new();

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
    Console.WriteLine("Ange önskad inchecksdatum");
    DateOnly fromDate = ConsoleInputReader.ReadDate("Checkin date");

    Console.WriteLine("Ange önskad utchecksdatum");
    DateOnly toDate = ConsoleInputReader.ReadDate("Checkout date");

    //välj rumstyp _RoomTypeService
    List<RoomType> roomTypes = _roomTypeService.FetchAllRoomTypes();

    Console.WriteLine("Ange önskad rumstyp");
    for (int i = 0; i < roomTypes.Count; i++)
    {
      Console.WriteLine($"{i + 1}: {roomTypes[i].Name}");
    }

    int menuChoice = ConsoleInputReader.ReadIntRange();

    //lediga rum?
    List<Room> rooms = _roomService.FetchAvailableRooms(
      fromDate,
      toDate,
      roomTypes[menuChoice - 1].Id
    );

    for (int i = 0; i < rooms.Count; i++)
    {
      Console.WriteLine($"{rooms[i].RoomNr}");
    }

    //rummet hålls direkt och kan inte bokas av någon annan

    //kunduppgifter

    string firstName = ConsoleInputReader.ReadNonEmptyText("Skriv in förnamn: ");
    string lastName = ConsoleInputReader.ReadNonEmptyText("Skriv in efternamn: ");
    string phoneNumber = ConsoleInputReader.ReadNonEmptyText("Skriv in telefonnummer: ");
    string email = ConsoleInputReader.ReadNonEmptyText("Skriv in email:");

    try
    {
      Booking booking = new(firstName, lastName, phoneNumber, email, 0m, false);

      //spara bokning
      _bookingService.CreateBooking(booking);
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Fel: {ex.Message}");
    }

    ConsoleInputReader.WaitForAnyKey();
  }
}
