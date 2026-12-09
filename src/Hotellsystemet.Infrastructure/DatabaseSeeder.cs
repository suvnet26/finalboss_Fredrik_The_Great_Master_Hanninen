using System.Data;
using DotNetEnv;
using MySql.Data.MySqlClient;

namespace Hotellsystemet.Infrastructure;

internal static class DatabaseSeeder
{
  internal static void Seed()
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
