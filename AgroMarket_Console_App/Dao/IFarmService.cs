using AgroMarket_Console_App.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Dao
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
