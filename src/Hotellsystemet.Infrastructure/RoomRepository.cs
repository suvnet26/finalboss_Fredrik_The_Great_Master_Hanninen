using System.Data;
using Dapper;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomRepository : BaseRepository, IRoomRepository
{
  public List<Room> GetRoomByRoomTypeIdForSpecifikPeriod(
    int roomTypeId,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    using IDbConnection connection = CreateConnection();

    IEnumerable<RoomRow> rows = connection.Query<RoomRow>(
      """
      SELECT r.Id, r.RoomTypeId, r.RoomNr, r.ActiveFrom, r.ActiveTo
      FROM Room r
       WHERE r.RoomTypeId=@roomTypeId
       AND r.ActiveFrom<=@fromDate
       AND (r.ActiveTo IS NULL OR r.ActiveTo>=@toDate)
       AND NOT EXISTS (
        SELECT 1
        FROM RoomToBooking rtb
        JOIN Booking b ON b.Id=rtb.BookingId
        WHERE rtb.RoomId=r.Id
        AND b.Status!= 'Cancelled'
        AND rtb.FromDate< @toDate
        AND rtb.ToDate>@fromDate
      );
      """,
      new
      {
        roomTypeId,
        fromDate,
        toDate,
      }
    );

    return
    [
      .. rows.Select(row => new Room(
        roomTypeId: row.RoomTypeId,
        roomNr: row.RoomNr,
        activeFrom: DateOnly.FromDateTime(row.ActiveFrom),
        activeTo: row.ActiveTo.HasValue ? DateOnly.FromDateTime(row.ActiveTo.Value) : null
      )
      {
        Id = row.Id,
      }),
    ];
  }

  public bool DeactivateRoom(int roomId, DateOnly newActiveTo)
  {
    return true;
  }

  public Room? GetRoomByRoomNumber(string roomNr)
  {
    return null;
  }

  public bool UpdateRoom(string roomNr, int newRoomTypeId, DateOnly newActiveFrom)
  {
    return true;
  }

  private sealed record RoomRow(
    int Id,
    int RoomTypeId,
    string RoomNr,
    DateTime ActiveFrom,
    DateTime? ActiveTo
  );
}
