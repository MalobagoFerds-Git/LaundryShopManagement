namespace LaundryDataLogic
{
    public class LaundryOrder
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string ServiceType { get; set; } = "";
        public decimal Kilos { get; set; }
        public decimal TotalBill { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public decimal AmountPaid { get; set; }
        public decimal Balance => TotalBill - AmountPaid;
    }
}
