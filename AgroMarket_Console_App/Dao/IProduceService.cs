using AgroMarket_Console_App.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Dao
{
    public interface IProduceService
    {
        Produce GetProduceById(int produceId);
        List<Produce> GetAllProduces();
        int AddProduce(Produce produceData);
        bool UpdateProduce(Produce produceData);
        bool DeleteProduce(int produceId);

        // Domain operation from the Produce class table
        void ReduceStock(int produceId, decimal kg);
    }
}
