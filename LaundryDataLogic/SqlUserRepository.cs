using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    public class SqlUserRepository : IUserRepository
    {
        public string? GetPasswordHash(string username)
        {
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand("SELECT PasswordHash FROM Admins WHERE Username = @u", con);
            cmd.Parameters.AddWithValue("@u", username);
            con.Open();
            return cmd.ExecuteScalar() as string;
        }
    }
}
