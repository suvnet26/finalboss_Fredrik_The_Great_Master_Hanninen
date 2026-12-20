using System.Text.RegularExpressions;

namespace Hotellsystemet.Domain.Entities;

public enum Status
{
  Confirmed,
  Completed,
  Cancelled,
}

public partial class Booking(
  string firstName,
  string lastName,
  string phoneNumber,
  string email,
  bool isPaid,
  Status status = Status.Confirmed
) : Entity
{
  public string FirstName { get; } = ValidateRequiredText(firstName, nameof(firstName));

  public string LastName { get; } = ValidateRequiredText(lastName, nameof(lastName));
  public string PhoneNumber { get; } = phoneNumber;
  public string Email { get; } = ValidateEmail(email, nameof(email));
  public bool IsPaid { get; } = isPaid;
  public Status Status { get; } = status;
  public DateTime? CreatedAt { get; init; }

  public static decimal CalculateTotalPrice(IEnumerable<RoomToBooking> stays) =>
    stays.Sum(stay => stay.StayTotal);

  // Kräver formatet något@något.något (utan mellanslag eller extra @)
  [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
  private static partial Regex EmailRegex();

  private static string ValidateEmail(string email, string paramName)
  {
    if (string.IsNullOrWhiteSpace(email))
    {
      throw new ArgumentException("cannot be empty", paramName);
    }

    if (!EmailRegex().IsMatch(email.Trim()))
    {
      throw new ArgumentException("Invalid email format", paramName);
    }

    return email.Trim();
  }

  private static string ValidateRequiredText(string name, string paramName)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      throw new ArgumentException("cannot be empty", paramName);
    }

    if (name.Any(char.IsDigit))
    {
      throw new ArgumentException("cannot include numbers", paramName);
    }
    return name.Trim();
  }
}
