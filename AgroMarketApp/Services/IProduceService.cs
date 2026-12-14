using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public interface IProduceService
    {
        Produce GetProduceById(int produceId);
        List<Produce> GetAllProduces();
        int AddProduce(Produce produceData);
        bool UpdateProduce(Produce produceData);
        bool DeleteProduce(int produceId);

        // Domain operations from the Produce class table
        void ReduceStock(int produceId, decimal kg);
        void RestoreStock(int produceId, decimal kg);
    }
}