using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public interface IFarmService
    {
        Farm GetFarmById(int farmId);
        List<Farm> GetAllFarms();
        int AddFarm(Farm farmData);
        bool UpdateFarm(Farm farmData);
        bool DeleteFarm(int farmId);

        // Domain operations from the Farm class table
        int ListProduce(Produce produce);
        bool DelistProduce(int farmId, int produceId);
    }
}