using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public interface IBuyerService
    {
        Buyer GetBuyerById(int buyerId);        // throws BuyerNotFoundException when missing
        List<Buyer> GetAllBuyers();
        int AddBuyer(Buyer buyerData);
        bool UpdateBuyer(Buyer buyerData);
        bool DeleteBuyer(int buyerId);

        // Domain operation from the Buyer class table
        int PlaceOrder(Order order);
    }
}