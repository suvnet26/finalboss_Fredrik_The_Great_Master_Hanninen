namespace Hotellsystemet.Domain.Entities;

public class RoomType(string name, string description, decimal price, int capacity) : Entity
{
  public string Name { get; } =
    string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.") : name;
  public string Description { get; } = description;
  public decimal Price { get; private set; } = ValidatePrice(price, nameof(price));
  public int Capacity { get; } = capacity;

  private static decimal ValidatePrice(decimal price, string paramName)
  {
    return decimal.IsNegative(price)
      ? throw new ArgumentException("Cannot be negative", paramName)
      : price;
  }

  public void UpdatePrice(decimal newPrice)
  {
    Price = ValidatePrice(newPrice, nameof(newPrice));
  }
}
