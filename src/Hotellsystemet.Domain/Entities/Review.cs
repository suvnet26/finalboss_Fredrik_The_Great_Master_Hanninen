namespace Hotellsystemet.Domain.Entities;

public class Review(int bookingId, int grade, DateTime createdAt, string? description = null)
  : Entity
{
  public int BookingId { get; } = bookingId;
  public int Grade { get; } = grade;
  public DateTime CreatedAt { get; } = createdAt;
  public string? Description { get; } = description;
}
