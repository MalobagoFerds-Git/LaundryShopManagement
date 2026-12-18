using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    public class SqlServiceRepository : IServiceRepository
    {
        public Dictionary<string, decimal> GetAll()
        {
            var result = new Dictionary<string, decimal>();
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand("SELECT ServiceName, PricePerKilo FROM Services ORDER BY ServiceId", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) result[r.GetString(0)] = r.GetDecimal(1);
            return result;
        }
    }
}
