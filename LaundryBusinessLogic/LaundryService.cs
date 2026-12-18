using System.Text;
using LaundryDataLogic;

namespace LaundryBusinessLogic
{
    public class LaundryService
    {
        private readonly ILaundryRepository _repo;
        private readonly IServiceRepository _serviceRepo;
        private readonly IPaymentRepository _payRepo;
        private Dictionary<string, decimal>? _services;

        public LaundryService()
            : this(new SqlLaundryRepository(), new SqlServiceRepository(), new SqlPaymentRepository()) { }

        public LaundryService(ILaundryRepository repo, IServiceRepository serviceRepo, IPaymentRepository payRepo)
        {
            _repo = repo;
            _serviceRepo = serviceRepo;
            _payRepo = payRepo;
        }

        // ---------- Services & pricing ----------
        public Dictionary<string, decimal> GetServices() => _services ??= _serviceRepo.GetAll();

        public decimal ComputeBill(string serviceType, decimal kilos)
        {
            var services = GetServices();
            if (!services.ContainsKey(serviceType)) return 0;
            return services[serviceType] * kilos;
        }

        // ---------- Function 1: Order intake ----------
        public LaundryOrder PlaceOrder(string name, string contact, string serviceType, decimal kilos)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Customer name is required.");
            if (name.Trim().Length > 100) throw new ArgumentException("Customer name is too long.");
            if (string.IsNullOrWhiteSpace(contact)) throw new ArgumentException("Contact number is required.");
            string cleanContact = contact.Trim();
            if (!cleanContact.All(char.IsDigit) || cleanContact.Length < 7 || cleanContact.Length > 15)
                throw new ArgumentException("Contact number must be 7 to 15 digits.");
            if (!GetServices().ContainsKey(serviceType)) throw new ArgumentException("Please select a service.");
            if (kilos <= 0) throw new ArgumentException("Kilos must be greater than 0.");
            if (kilos > 100) throw new ArgumentException("Kilos cannot be more than 100 per order.");

            var order = new LaundryOrder
            {
                CustomerName = name.Trim(),
                ContactNumber = cleanContact,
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

        public LaundryOrder GetOrder(int id)
        {
            return _repo.GetById(id) ?? throw new InvalidOperationException("Order not found.");
        }

        // ---------- Function 2: Status workflow ----------
        // Pending -> Accepted -> Ready -> Claimed   (Pending -> Declined)
        public void AcceptOrder(int id) => ChangeStatus(id, "Pending", "Accepted");
        public void DeclineOrder(int id) => ChangeStatus(id, "Pending", "Declined");
        public void MarkReady(int id) => ChangeStatus(id, "Accepted", "Ready");

        public void MarkClaimed(int id)
        {
            var order = GetOrder(id);
            if (order.Status != "Ready")
                throw new InvalidOperationException(
                    $"Order #{id} is currently {order.Status}. Only Ready orders can be set to Claimed.");
            if (order.Balance > 0)
                throw new InvalidOperationException(
                    $"Order #{id} still has an unpaid balance of ₱{order.Balance:N2}. Record the payment first.");

            order.Status = "Claimed";
            _repo.Update(order);
        }

        private void ChangeStatus(int id, string requiredStatus, string newStatus)
        {
            var order = GetOrder(id);
            if (order.Status != requiredStatus)
                throw new InvalidOperationException(
                    $"Order #{id} is currently {order.Status}. Only {requiredStatus} orders can be set to {newStatus}.");

            order.Status = newStatus;
            _repo.Update(order);
        }

        // ---------- Function 3: Payment ----------
        // Returns the change to give back to the customer.
        public decimal RecordPayment(int id, decimal amountGiven)
        {
            if (amountGiven <= 0) throw new ArgumentException("Enter a payment amount greater than 0.");

            var order = GetOrder(id);
            if (order.Status == "Pending")
                throw new InvalidOperationException("Accept the order before recording a payment.");
            if (order.Status == "Declined")
                throw new InvalidOperationException("A declined order cannot be paid.");
            if (order.Balance <= 0)
                throw new InvalidOperationException("This order is already fully paid.");

            decimal applied = Math.Min(amountGiven, order.Balance);
            _payRepo.Add(id, applied);
            return amountGiven - applied;
        }

        public string BuildReceipt(int id)
        {
            var o = GetOrder(id);
            var sb = new StringBuilder();
            sb.AppendLine("===== LAUNDRY SHOP RECEIPT =====");
            sb.AppendLine($"Order #{o.Id}   {o.DateCreated:MMM dd, yyyy hh:mm tt}");
            sb.AppendLine($"Customer: {o.CustomerName} ({o.ContactNumber})");
            sb.AppendLine($"Service:  {o.ServiceType}");
            sb.AppendLine($"Kilos:    {o.Kilos:N1}");
            sb.AppendLine($"Total:    ₱{o.TotalBill:N2}");
            sb.AppendLine($"Paid:     ₱{o.AmountPaid:N2}");
            sb.AppendLine($"Balance:  ₱{o.Balance:N2}");
            sb.AppendLine($"Status:   {o.Status}");
            return sb.ToString();
        }
    }
}
