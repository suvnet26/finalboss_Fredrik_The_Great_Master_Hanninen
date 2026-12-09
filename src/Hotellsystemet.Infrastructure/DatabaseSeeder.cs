using System.Data;
using DotNetEnv;
using MySql.Data.MySqlClient;

namespace Hotellsystemet.Infrastructure;

public static class DatabaseSeeder
{
  public static void Seed()
  {
    Env.Load();

    string _connectionString =
      Environment.GetEnvironmentVariable("CONNECTION_STRING")
      ?? throw new InvalidOperationException("Did not find a CONNECTION_STRING");

    //skapa anslutningsobjekt till databasen
    using (IDbConnection connection = new MySqlConnection(_connectionString))
    {
      connection.Open();
    }
  }
}
