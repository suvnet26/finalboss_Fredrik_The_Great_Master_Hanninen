using System.Data;
using Dapper;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

// TODO: Lägg in stored procedure
public class BookingRepository : BaseRepository, IBookingRepository
{
  public (string, bool) CreateBooking(Booking booking, RoomToBooking roomToBooking)
  {
    using IDbConnection connection = CreateConnection();
    connection.Open();
    using IDbTransaction transaction = connection.BeginTransaction();

    try
    {
      DateTime createdAt = DateTime.Now;

      int bookingId = connection.QuerySingle<int>(
        """
        INSERT INTO Booking(FirstName, LastName, PhoneNumber, Email, IsPaid, Status, CreatedAt)
        VALUES (@FirstName, @LastName, @PhoneNumber, @Email, @IsPaid, @Status, @CreatedAt);
        SELECT LAST_INSERT_ID();
        """,
        new
        {
          booking.FirstName,
          booking.LastName,
          booking.PhoneNumber,
          booking.Email,
          booking.IsPaid,
          Status = booking.Status.ToString(),
          CreatedAt = createdAt,
        },
        transaction: transaction
      );

      connection.Execute(
        """
        INSERT INTO RoomToBooking(BookingId, RoomId, FromDate, ToDate, PriceAtBooking)
        VALUES(@bookingId, @RoomId, @FromDate, @ToDate, @PriceAtBooking);
        """,
        new
        {
          bookingId,
          roomToBooking.RoomId,
          FromDate = roomToBooking.FromDate.ToDateTime(TimeOnly.MinValue),
          ToDate = roomToBooking.ToDate.ToDateTime(TimeOnly.MinValue),
          roomToBooking.PriceAtBooking,
        },
        transaction: transaction
      );

      transaction.Commit();
      return (
        $"Bokning {bookingId}, skapad: {createdAt}\n{booking.FirstName} {booking.LastName} med incheckningsdatum: {roomToBooking.FromDate} och utcheckningsdatum: {roomToBooking.ToDate} (totalt {roomToBooking.StayTotal:C}) har sparats!",
        true
      );
    }
    catch
    {
      transaction.Rollback();
      throw;
    }
  }
}
