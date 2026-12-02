namespace Hotellsystemet.Domain.Entities
{
  public class Room(int roomTypeId, string roomNr, DateOnly activeFrom, DateOnly? activeTo = null)
    : Entity
  {
    public int RoomTypeId { get; } = roomTypeId;
    public string RoomNr { get; } = roomNr;

    public DateOnly ActiveFrom { get; } = activeFrom;

    public DateOnly? ActiveTo { get; private set; } = activeTo;
  }
}
