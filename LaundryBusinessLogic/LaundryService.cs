using LaundryDataLogic;

namespace LaundryBusinessLogic
{
    public class LaundryService
    {
        private readonly ILaundryRepository _repo;

        public LaundryService(ILaundryRepository repo)
        {
            _repo = repo;
        }

        public static readonly Dictionary<string, decimal> Services = new()
        {
            { "Wash & Fold", 30m },
            { "Wash, Dry & Fold", 40m },
            { "Bedsheet / Comforter", 60m }
        };

        public decimal ComputeBill(string serviceType, decimal kilos)
        {
            if (!Services.ContainsKey(serviceType)) return 0;
            return Services[serviceType] * kilos;
        }

        public LaundryOrder PlaceOrder(string name, string contact, string serviceType, decimal kilos)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Customer name is required.");
            if (string.IsNullOrWhiteSpace(contact)) throw new ArgumentException("Contact number is required.");
            if (!Services.ContainsKey(serviceType)) throw new ArgumentException("Please select a service.");
            if (kilos <= 0) throw new ArgumentException("Kilos must be greater than 0.");

            var order = new LaundryOrder
            {
                CustomerName = name.Trim(),
                ContactNumber = contact.Trim(),
                ServiceType = serviceType,
                Kilos = kilos,
                TotalBill = ComputeBill(serviceType, kilos),
                Status = "Pending",
                DateCreated = DateTime.Now
            };
            _repo.Add(order);
            return order;
        }

        public List<LaundryOrder> GetAllOrders()
        {
            return _repo.GetAll().OrderByDescending(o => o.Id).ToList();
        }

        public void AcceptOrder(int id) => ChangeStatus(id, "Pending", "Accepted");
        public void DeclineOrder(int id) => ChangeStatus(id, "Pending", "Declined");
        public void MarkReady(int id) => ChangeStatus(id, "Accepted", "Ready");
        public void MarkClaimed(int id) => ChangeStatus(id, "Ready", "Claimed");

        private void ChangeStatus(int id, string requiredStatus, string newStatus)
        {
            var order = _repo.GetAll().FirstOrDefault(o => o.Id == id)
                ?? throw new InvalidOperationException("Order not found.");

            if (order.Status != requiredStatus)
                throw new InvalidOperationException(
                    $"Order #{id} is currently {order.Status}. Only {requiredStatus} orders can be set to {newStatus}.");

            order.Status = newStatus;
            _repo.Update(order);
        }
    }
}