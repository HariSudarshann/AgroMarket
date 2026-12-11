using AgroMarket_Console_App.Entity;


namespace AgroMarket_Console_App.Dao
{
    public interface IBuyerService
    {
        Buyer GetBuyerById(int buyerId);
        List<Buyer> GetAllBuyers();
        int AddBuyer(Buyer buyerData);
        bool UpdateBuyer(Buyer buyerData);
        bool DeleteBuyer(int buyerId);

        // Domain operation from the Buyer class table
        int PlaceOrder(Order order);
    }
}
