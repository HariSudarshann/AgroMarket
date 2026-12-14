using AgroMarketApp.Entity;

namespace AgroMarketApp.Dao
{
    public interface IProduceDao
    {
        Produce GetProduceById(int produceId);            // returns null when not found
        List<Produce> GetAllProduces();
        int AddProduce(Produce produceData);
        bool UpdateProduce(Produce produceData);
        bool DeleteProduce(int produceId);
        bool DeleteProduceForFarm(int farmId, int produceId);

        // Stock changes. The 'expectedQty' check is what makes the update safe (optimistic concurrency).
        bool TryReduceStock(int produceId, decimal expectedQty, decimal kg);
        void RestoreStock(int produceId, decimal kg);
    }
}
