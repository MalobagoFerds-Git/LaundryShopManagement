using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    public class SqlPaymentRepository : IPaymentRepository
    {
        public void Add(int orderId, decimal amount)
        {
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand("INSERT INTO Payments (OrderId, AmountPaid) VALUES (@o, @a)", con);
            cmd.Parameters.AddWithValue("@o", orderId);
            cmd.Parameters.AddWithValue("@a", amount);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
