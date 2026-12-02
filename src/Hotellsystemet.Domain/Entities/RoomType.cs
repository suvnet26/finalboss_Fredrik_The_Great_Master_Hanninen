namespace Hotellsystemet.Domain.Entities;

public class RoomType(string name, string description, decimal price, int capacity) : Entity
{
  public string Name { get; } = name;
  public string Description { get; } = description;
  public decimal Price { get; } = price;
  public int Capacity { get; } = capacity;
}
