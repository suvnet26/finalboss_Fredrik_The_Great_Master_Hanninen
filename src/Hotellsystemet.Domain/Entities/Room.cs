namespace Hotellsystemet.Domain.Entities;

public class Room(int roomTypeId, string roomNr, DateOnly activeFrom, DateOnly? activeTo = null)
  : Entity
{
  public int RoomTypeId { get; } = roomTypeId;
  public string RoomNr { get; } = ValidateRoomNr(roomNr, nameof(roomNr));

  public DateOnly ActiveFrom { get; } = activeFrom;

  public DateOnly? ActiveTo { get; private set; } = activeTo;

  private static string ValidateRoomNr(string roomNr, string paramName)
  {
    if (string.IsNullOrWhiteSpace(roomNr))
    {
      throw new ArgumentException("Cannot be empty", paramName);
    }

    if (!roomNr.All(char.IsDigit))
      throw new ArgumentException("Has to be numbers only", paramName);

    return roomNr.Trim();
  }
}
