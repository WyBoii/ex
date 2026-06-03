using Npgsql;

namespace ex.Services
{
    public class DatabaseService
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Database=Integral;Username=postgres;Password=1234";

        public void SaveResult(double a, double b, double result)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            string sql = @"
                INSERT INTO Integrals(A, B, Result)
                VALUES(@a, @b, @result)";

            using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("a", a);
            command.Parameters.AddWithValue("b", b);
            command.Parameters.AddWithValue("result", result);

            command.ExecuteNonQuery();
        }
    }
}