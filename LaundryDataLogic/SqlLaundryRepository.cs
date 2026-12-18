using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    public class SqlLaundryRepository : ILaundryRepository
    {
        private const string SelectSql = @"
            SELECT o.OrderId, c.FullName, c.ContactNumber, s.ServiceName, o.Kilos, o.TotalBill,
                   o.Status, o.DateCreated,
                   ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.OrderId = o.OrderId), 0) AS AmountPaid
            FROM Orders o
            JOIN Customers c ON c.CustomerId = o.CustomerId
            JOIN Services  s ON s.ServiceId  = o.ServiceId";

        public List<LaundryOrder> GetAll()
        {
            var list = new List<LaundryOrder>();
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand(SelectSql + " ORDER BY o.OrderId", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public LaundryOrder? GetById(int id)
        {
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand(SelectSql + " WHERE o.OrderId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        // Saves customer (if new) and the order together in one transaction.
        public void Add(LaundryOrder order)
        {
            using var con = Db.CreateConnection();
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                int customerId;
                using (var find = new SqlCommand("SELECT CustomerId FROM Customers WHERE ContactNumber = @c", con, tx))
                {
                    find.Parameters.AddWithValue("@c", order.ContactNumber);
                    var found = find.ExecuteScalar();
                    if (found != null)
                    {
                        customerId = (int)found;
                    }
                    else
                    {
                        using var ins = new SqlCommand(
                            "INSERT INTO Customers (FullName, ContactNumber) OUTPUT INSERTED.CustomerId VALUES (@n, @c)", con, tx);
                        ins.Parameters.AddWithValue("@n", order.CustomerName);
                        ins.Parameters.AddWithValue("@c", order.ContactNumber);
                        customerId = (int)ins.ExecuteScalar()!;
                    }
                }

                int serviceId;
                using (var svc = new SqlCommand("SELECT ServiceId FROM Services WHERE ServiceName = @n", con, tx))
                {
                    svc.Parameters.AddWithValue("@n", order.ServiceType);
                    var sid = svc.ExecuteScalar();
                    if (sid == null) throw new InvalidOperationException("Service not found in database.");
                    serviceId = (int)sid;
                }

                using (var ord = new SqlCommand(
                    @"INSERT INTO Orders (CustomerId, ServiceId, Kilos, TotalBill, Status, DateCreated)
                      OUTPUT INSERTED.OrderId VALUES (@c, @s, @k, @t, @st, @d)", con, tx))
                {
                    ord.Parameters.AddWithValue("@c", customerId);
                    ord.Parameters.AddWithValue("@s", serviceId);
                    ord.Parameters.AddWithValue("@k", order.Kilos);
                    ord.Parameters.AddWithValue("@t", order.TotalBill);
                    ord.Parameters.AddWithValue("@st", order.Status);
                    ord.Parameters.AddWithValue("@d", order.DateCreated);
                    order.Id = (int)ord.ExecuteScalar()!;
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Update(LaundryOrder order)
        {
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand("UPDATE Orders SET Status = @s WHERE OrderId = @id", con);
            cmd.Parameters.AddWithValue("@s", order.Status);
            cmd.Parameters.AddWithValue("@id", order.Id);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        private static LaundryOrder Map(SqlDataReader r) => new LaundryOrder
        {
            Id = r.GetInt32(0),
            CustomerName = r.GetString(1),
            ContactNumber = r.GetString(2),
            ServiceType = r.GetString(3),
            Kilos = r.GetDecimal(4),
            TotalBill = r.GetDecimal(5),
            Status = r.GetString(6),
            DateCreated = r.GetDateTime(7),
            AmountPaid = r.GetDecimal(8)
        };
    }
}
