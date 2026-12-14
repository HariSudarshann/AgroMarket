using AgroMarketApp.Entity;


namespace AgroMarketApp.Dao
{
    public interface IBuyerDao
    {
        Buyer GetBuyerById(int buyerId);
        List<Buyer> GetAllBuyers();
        int AddBuyer(Buyer buyerData);
        bool UpdateBuyer(Buyer buyerData);
        bool DeleteBuyer(int buyerId);

        // Domain operation from the Buyer class table
        //int PlaceOrder(Order order);
    }
}
