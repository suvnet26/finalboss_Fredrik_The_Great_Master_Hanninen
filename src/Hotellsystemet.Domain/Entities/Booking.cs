namespace Hotellsystemet.Domain.Entities;

public enum Status
{
  Confirmed,
  Completed,
  Cancelled,
}

public class Booking(
  string firstName,
  string lastName,
  string phoneNumber,
  string email,
  decimal totalPrice,
  bool isPaid,
  Status status = Status.Confirmed
) : Entity
{
  public string FirstName { get; } = ValidateName(firstName, nameof(firstName));

  public string LastName { get; } = ValidateName(lastName, nameof(lastName));
  public string PhoneNumber { get; } = phoneNumber;
  public string Email { get; } = email;
  public decimal TotalPrice { get; } = totalPrice;
  public bool IsPaid { get; } = isPaid;
  public Status Status { get; } = status;

  private static string ValidateName(string name, string paramName)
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
