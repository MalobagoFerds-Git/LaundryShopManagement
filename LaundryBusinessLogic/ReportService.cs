using System.Data;
using LaundryDataLogic;

namespace LaundryBusinessLogic
{
    // Function 4: Reports and dashboard
    public class ReportService
    {
        private readonly IReportRepository _repo;

        public ReportService() : this(new SqlReportRepository()) { }

        public ReportService(IReportRepository repo)
        {
            _repo = repo;
        }

        public DataTable GetDailySales(DateTime from, DateTime to)
        {
            if (from.Date > to.Date) throw new ArgumentException("The 'From' date cannot be later than the 'To' date.");
            return _repo.GetDailySales(from, to);
        }

        public DataTable GetPendingOrders() => _repo.GetPendingOrders();

        public DataTable GetTopCustomers() => _repo.GetTopCustomers(5);

        public decimal GetTodaySales()
        {
            var table = _repo.GetDailySales(DateTime.Today, DateTime.Today);
            return table.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["Sales"]));
        }

        public int GetPendingCount() => _repo.GetPendingOrders().Rows.Count;
    }
}
