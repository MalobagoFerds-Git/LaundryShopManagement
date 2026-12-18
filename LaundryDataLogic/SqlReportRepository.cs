using System.Data;
using Microsoft.Data.SqlClient;

namespace LaundryDataLogic
{
    public class SqlReportRepository : IReportRepository
    {
        public DataTable GetDailySales(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT CAST(PaymentDate AS DATE) AS [Date], COUNT(*) AS Payments, SUM(AmountPaid) AS Sales
                FROM Payments
                WHERE PaymentDate >= @from AND PaymentDate < DATEADD(DAY, 1, @to)
                GROUP BY CAST(PaymentDate AS DATE)
                ORDER BY CAST(PaymentDate AS DATE) DESC";
            return Fill(sql, c =>
            {
                c.Parameters.AddWithValue("@from", from.Date);
                c.Parameters.AddWithValue("@to", to.Date);
            });
        }

        public DataTable GetPendingOrders()
        {
            const string sql = @"
                SELECT o.OrderId AS [Order #], c.FullName AS Customer, s.ServiceName AS Service,
                       o.Status, o.TotalBill AS Total
                FROM Orders o
                JOIN Customers c ON c.CustomerId = o.CustomerId
                JOIN Services  s ON s.ServiceId  = o.ServiceId
                WHERE o.Status IN ('Pending','Accepted','Ready')
                ORDER BY o.OrderId";
            return Fill(sql, _ => { });
        }

        public DataTable GetTopCustomers(int top)
        {
            const string sql = @"
                SELECT TOP (@n) c.FullName AS Customer, COUNT(*) AS Orders, SUM(o.TotalBill) AS TotalSpent
                FROM Orders o
                JOIN Customers c ON c.CustomerId = o.CustomerId
                WHERE o.Status <> 'Declined'
                GROUP BY c.FullName
                ORDER BY SUM(o.TotalBill) DESC";
            return Fill(sql, c => c.Parameters.AddWithValue("@n", top));
        }

        private static DataTable Fill(string sql, Action<SqlCommand> bind)
        {
            var table = new DataTable();
            using var con = Db.CreateConnection();
            using var cmd = new SqlCommand(sql, con);
            bind(cmd);
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }
    }
}
