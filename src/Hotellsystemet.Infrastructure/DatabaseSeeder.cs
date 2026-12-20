using System.Data;
using Dapper;
using DotNetEnv;
using MySql.Data.MySqlClient;

namespace Hotellsystemet.Infrastructure;

public static class DatabaseSeeder
{
  public static void ResetAndSeed()
  {
    Env.TraversePath().Load();

    string _connectionString =
      Environment.GetEnvironmentVariable("CONNECTION_STRING")
      ?? throw new InvalidOperationException("Did not find a CONNECTION_STRING");

    //skapa anslutningsobjekt till databasen
    using (IDbConnection connection = new MySqlConnection(_connectionString))
    {
      connection.Open();

      string schemaPath = Path.Combine(AppContext.BaseDirectory, "Sql", "schema.sql");
      string schemaSql = File.ReadAllText(schemaPath);
      connection.Execute(schemaSql);

      using (IDbTransaction transaction = connection.BeginTransaction())
      {
        try
        {
          string sqlPath = Path.Combine(AppContext.BaseDirectory, "Sql", "seed_data.sql");
          string seedSql = File.ReadAllText(sqlPath);

          connection.Execute(seedSql, transaction: transaction);

          transaction.Commit();
        }
        catch
        {
          transaction.Rollback();
          throw;
        }
      }
      connection.Close();
    }
  }
}
