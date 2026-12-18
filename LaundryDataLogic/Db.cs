using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    // The only place that knows the connection string.
    public static class Db
    {
        private const string DefaultConnection =
            @"Server=localhost\SQLEXPRESS;Database=LaundryShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Set the LAUNDRY_CONNECTION environment variable to use a different server without editing code.
        public static string ConnectionString =>
            Environment.GetEnvironmentVariable("LAUNDRY_CONNECTION") ?? DefaultConnection;

        public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
    }
}
