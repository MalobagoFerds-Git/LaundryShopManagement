namespace LaundryDataLogic
{
    public interface ILaundryRepository
    {
        List<LaundryOrder> GetAll();
        void Add(LaundryOrder order);
        void Update(LaundryOrder order);
    }
}