namespace Hotellsystemet.Application.DTOs;

public record CreateBookingRequest(
  string FirstName,
  string LastName,
  string PhoneNumber,
  string Email,
  int RoomTypeId,
  DateOnly FromDate,
  DateOnly ToDate,
  bool IsPaid = false
);
