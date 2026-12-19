using Hotellsystemet.Application.DTOs;
using Hotellsystemet.Application.Services;
using Hotellsystemet.Domain.Entities;
using Hotellsystemet.UI.interfaces;
using Hotellsystemet.UI.Utils;

namespace Hotellsystemet.UI;

public class RoomManagementMenu(RoomService roomService, BookingService bookingService)
  : IMenuOption
{
  public string Title { get; } = "Rumshantering";

  private readonly RoomTypeService _roomTypeService = new();
  private readonly RoomService _roomService = roomService;
  private readonly BookingService _bookingService = bookingService;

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

    int roomTypeChoice = ConsoleInputReader.ReadIntRange();

    //lediga rum?
    List<Room> rooms = _roomService.FetchAvailableRooms(
      fromDate,
      toDate,
      roomTypes[roomTypeChoice - 1].Id
    );

    if (rooms.Count == 0)
    {
      Console.WriteLine(
        $"Tyvärr finns inga lediga rum av typen: [{roomTypes[roomTypeChoice - 1].Name}] för vald period"
      );
    }

    //systemet väljer ett rum från listan

    //rummet hålls direkt och kan inte bokas av någon annan

    //kunduppgifter

    string firstName = ConsoleInputReader.ReadNonEmptyText("Skriv in förnamn: ");
    string lastName = ConsoleInputReader.ReadNonEmptyText("Skriv in efternamn: ");
    string phoneNumber = ConsoleInputReader.ReadNonEmptyText("Skriv in telefonnummer: ");
    string email = ConsoleInputReader.ReadNonEmptyText("Skriv in email:");

    try
    {
      CreateBookingRequest request = new(
        FirstName: firstName,
        LastName: lastName,
        PhoneNumber: phoneNumber,
        Email: email,
        RoomTypeId: roomTypes[roomTypeChoice - 1].Id,
        FromDate: fromDate,
        ToDate: toDate
      );

      //spara bokning
      (string message, bool isCreated) = _bookingService.CreateBooking(request);

      if (isCreated)
      {
        Console.WriteLine(message);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Fel: {ex.Message}");
    }

    ConsoleInputReader.WaitForAnyKey();
  }
}
