using System.Text.Json;

namespace LaundryDataLogic
{
    public class LaundryRepository : ILaundryRepository
    {
        private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "orders.json");

        public List<LaundryOrder> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<LaundryOrder>();
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<LaundryOrder>>(json) ?? new List<LaundryOrder>();
        }

        public LaundryOrder? GetById(int id) => GetAll().FirstOrDefault(o => o.Id == id);

        public void Add(LaundryOrder order)
        {
            var orders = GetAll();
            order.Id = orders.Count == 0 ? 1 : orders.Max(o => o.Id) + 1;
            orders.Add(order);
            SaveAll(orders);
        }

        public void Update(LaundryOrder order)
        {
            var orders = GetAll();
            int index = orders.FindIndex(o => o.Id == order.Id);
            if (index >= 0)
            {
                orders[index] = order;
                SaveAll(orders);
            }
        }

        private void SaveAll(List<LaundryOrder> orders)
        {
            string json = JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}