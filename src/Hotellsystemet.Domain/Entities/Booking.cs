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
  public string FirstName { get; } =
    string.IsNullOrWhiteSpace(firstName)
      ? throw new ArgumentException("Name cannot be empty")
      : firstName;
  public string LastName { get; } =
    string.IsNullOrWhiteSpace(lastName)
      ? throw new ArgumentException("Last name cannot be empty")
      : lastName;
  public string PhoneNumber { get; } = phoneNumber;
  public string Email { get; } = email;
  public decimal TotalPrice { get; } = totalPrice;
  public bool IsPaid { get; } = isPaid;
  public Status Status { get; } = status;
}
