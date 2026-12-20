using System.Data;
using Dapper;
using Hotellsystemet.Application.Interfaces;
using Hotellsystemet.Domain.Entities;

namespace Hotellsystemet.Infrastructure;

public class RoomTypeRepository : BaseRepository, IRoomTypeRepository
{
  public RoomType? GetById(int id)
  {
    using IDbConnection connection = CreateConnection();

    RoomTypeRow? row = connection.QuerySingleOrDefault<RoomTypeRow>(
      """
      SELECT Id, Name, Description, Price, Capacity
      FROM RoomType
      WHERE Id = @id;
      """,
      new { id }
    );

    if (row is null)
    {
      return null;
    }

    return new RoomType(
      name: row.Name,
      description: row.Description ?? string.Empty,
      price: row.Price,
      capacity: row.Capacity
    )
    {
      Id = row.Id,
    };
  }

  public RoomType? GetRoomTypeByName(Status status)
  {
    return null;
  }

  private sealed record RoomTypeRow(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Capacity
  );
}
