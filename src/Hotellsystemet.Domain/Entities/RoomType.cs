namespace Hotellsystemet.Domain.Entities;

public class RoomType(string name, string description, decimal price, int capacity) : Entity
{
  public string Name { get; } =
    string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.") : name;
  public string Description { get; } = description;
  public decimal Price { get; } = price;
  public int Capacity { get; } = capacity;
}
