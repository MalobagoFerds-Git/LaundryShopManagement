namespace LaundryDataLogic
{
    public interface ILaundryRepository
    {
        List<LaundryOrder> GetAll();
        LaundryOrder? GetById(int id);
        void Add(LaundryOrder order);
        void Update(LaundryOrder order);
    }

    public interface IServiceRepository
    {
        Dictionary<string, decimal> GetAll();
    }

    public interface IPaymentRepository
    {
        void Add(int orderId, decimal amount);
    }

    public interface IUserRepository
    {
        string? GetPasswordHash(string username);
    }

    public interface IReportRepository
    {
        System.Data.DataTable GetDailySales(DateTime from, DateTime to);
        System.Data.DataTable GetPendingOrders();
        System.Data.DataTable GetTopCustomers(int top);
    }
}
