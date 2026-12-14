using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;

namespace AgroMarketApp.Services
{
    public class ProduceService : IProduceService
    {
        private const int MaxAttempts = 3;

        private readonly IProduceDao _produceDao;

        public ProduceService() : this(new ProduceDao()) { }

        public ProduceService(IProduceDao produceDao)
        {
            this._produceDao = produceDao ?? throw new ArgumentNullException(nameof(produceDao));
        }

        public Produce GetProduceById(int produceId) => _produceDao.GetProduceById(produceId);

        public List<Produce> GetAllProduces() => _produceDao.GetAllProduces();

        public int AddProduce(Produce produceData)
        {
            ValidateProduce(produceData);
            return _produceDao.AddProduce(produceData);
        }

        public bool UpdateProduce(Produce produceData)
        {
            ValidateProduce(produceData);
            return _produceDao.UpdateProduce(produceData);
        }

        public bool DeleteProduce(int produceId) => _produceDao.DeleteProduce(produceId);

        // Reserves stock. If another order changes the stock first, read it again and retry.
        public void ReduceStock(int produceId, decimal kg)
        {
            if (kg <= 0) throw new ArgumentOutOfRangeException(nameof(kg), "Quantity must be greater than zero.");

            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Produce current = _produceDao.GetProduceById(produceId)
                    ?? throw new InvalidOperationException($"Produce {produceId} was not found.");

                if (current.QuantityKg < kg)
                    throw new InsufficientProduceException(
                        $"Only {current.QuantityKg} kg of {current.CropName} is listed; {kg} kg requested.");

                if (_produceDao.TryReduceStock(produceId, current.QuantityKg, kg))
                    return; 
            }

            throw new StockReservationConflictException(
                $"Stock for produce {produceId} kept changing; the reservation was abandoned after {MaxAttempts} attempts.");
        }

        public void RestoreStock(int produceId, decimal kg)
        {
            if (kg <= 0) throw new ArgumentOutOfRangeException(nameof(kg), "Quantity must be greater than zero.");
            _produceDao.RestoreStock(produceId, kg);
        }

        // Business rules checked before anything is saved.
        // The entity setters already enforce these; the service checks again so the rule is visible here.
        private static void ValidateProduce(Produce produce)
        {
            if (produce == null) throw new ArgumentNullException(nameof(produce));
            if (produce.QuantityKg < 0) throw new InvalidListingException("QuantityKg can never be negative.");
            if (produce.PricePerKg < 0) throw new InvalidListingException("PricePerKg cannot be negative.");
            if (produce.BestBeforeDate.Date < produce.HarvestDate.Date)
                throw new InvalidListingException("BestBeforeDate cannot be before HarvestDate.");
        }
    }
}