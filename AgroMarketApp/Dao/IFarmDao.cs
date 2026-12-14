using AgroMarketApp.Entity;

namespace AgroMarketApp.Dao
{
    public interface IFarmDao
    {
        Farm GetFarmById(int farmId);
        List<Farm> GetAllFarms();
        int AddFarm(Farm farmData);
        bool UpdateFarm(Farm farmData);
        bool DeleteFarm(int farmId);

        // Domain operations from the Farm class table
        //int ListProduce(Produce produce);
        //bool DelistProduce(int farmId, int produceId);
    }
}
