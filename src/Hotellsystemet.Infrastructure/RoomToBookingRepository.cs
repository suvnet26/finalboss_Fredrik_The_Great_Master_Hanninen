using System.Data;
using Dapper;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomToBookingRepository : BaseRepository, IRoomToBookingRepository
{
  public List<RoomToBooking> GetExistingBookingsByRoomsForSpecifikPeriod(
    List<Room> rooms,
    DateOnly fromDate,
    DateOnly toDate
  )
  {
    if (rooms.Count == 0)
      return [];

    List<int> roomIds = [.. rooms.Select(room => room.Id)];

    using IDbConnection connection = CreateConnection();

    IEnumerable<RoomToBookingRow> rows = connection.Query<RoomToBookingRow>(
      """
      SELECT rtb.Id, rtb.BookingId, rtb.RoomId, rtb.FromDate, rtb.ToDate,
      rtb.PriceAtBooking, rtb.CheckInDate, rtb.CheckOutDate
      FROM RoomToBooking rtb
      JOIN Booking b ON b.Id=rtb.BookingId
      WHERE rtb.RoomId IN @roomIds
      AND b.Status != 'Cancelled'
      AND rtb.FromDate< @toDate
      AND rtb.ToDate> @fromDate;
      """,
      new
      {
        roomIds,
        fromDate = fromDate.ToDateTime(TimeOnly.MinValue),
        toDate = toDate.ToDateTime(TimeOnly.MinValue),
      }
    );

    return
    [
      .. rows.Select(row => new RoomToBooking(
        bookingId: row.BookingId,
        roomId: row.RoomId,
        fromDate: DateOnly.FromDateTime(row.FromDate),
        toDate: DateOnly.FromDateTime(row.ToDate),
        priceAtBooking: row.PriceAtBooking,
        checkInDate: row.CheckInDate,
        checkOutDate: row.CheckOutDate
      )
      {
        Id = row.Id,
      }),
    ];
  }

  public List<RoomToBooking> GetExistingBookingsByRoomId(int roomId)
  {
    return [];
  }

  //Databasöverättning som stannar i Infrastructure
  private sealed record RoomToBookingRow(
    int Id,
    int BookingId,
    int RoomId,
    DateTime FromDate,
    DateTime ToDate,
    decimal PriceAtBooking,
    DateTime? CheckInDate,
    DateTime? CheckOutDate
  );
}
