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
      int bookingId = connection.QuerySingle<int>(
        """
        INSERT INTO Booking(FirstName, LastName, PhoneNumber, Email, TotalPrice, IsPaid, Status, CreatedAt)
        VALUES (@FirstName, @LastName, @PhoneNumber, @Email, @TotalPrice, @IsPaid, @Status, @CreatedAt);
        SELECT LAST_INSERT_ID();
        """,
        new
        {
          booking.FirstName,
          booking.LastName,
          booking.PhoneNumber,
          booking.Email,
          TotalPrice = 0m,
          IsPaid = false,
          Status = Status.Confirmed.ToString(),
          CreatedAt = DateTime.Now,
        },
        transaction: transaction
      );

      connection.Execute(
        """
        INSERT INTO RoomToBooking(BookingId, RoomId, FromDate, ToDate)
        VALUES(@bookingId, @roomId, @fromDate, @toDate)
        """,
        new
        {
          bookingId,
          roomToBooking.RoomId,
          FromDate = roomToBooking.FromDate.ToDateTime(TimeOnly.MinValue),
          ToDate = roomToBooking.ToDate.ToDateTime(TimeOnly.MinValue),
        },
        transaction: transaction
      );

      transaction.Commit();
      return (
        $"Bokning {bookingId}, skapad: {booking.CreatedAt}\n{booking.FirstName} {booking.LastName} med incheckningsdatum: {roomToBooking.FromDate} och utcheckningsdatum: {roomToBooking.ToDate} har sparats!",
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
