using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;

namespace AgroMarketApp.Services
{
    public class FarmService : IFarmService
    {
        private readonly IFarmDao _farmDao;
        private readonly IProduceDao _produceDao;

        // Used by the program: creates the real DAO classes.
        public FarmService() : this(new FarmDao(), new ProduceDao()) { }

        // Used by tests: a Moq mock can be passed in.
        public FarmService(IFarmDao farmDao, IProduceDao produceDao)
        {
            this._farmDao = farmDao ?? throw new ArgumentNullException(nameof(farmDao));
            this._produceDao = produceDao ?? throw new ArgumentNullException(nameof(produceDao));
        }

        public Farm GetFarmById(int farmId) =>_farmDao.GetFarmById(farmId);

        public List<Farm> GetAllFarms() => _farmDao.GetAllFarms();

        public int AddFarm(Farm farmData)
        {
            ValidateFarm(farmData);
            return _farmDao.AddFarm(farmData);
        }

        public bool UpdateFarm(Farm farmData)
        {
            ValidateFarm(farmData);
            return _farmDao.UpdateFarm(farmData);
        }

        public bool DeleteFarm(int farmId) => _farmDao.DeleteFarm(farmId);

        // Business rule: the farm must exist before produce can be listed under it.
        public int ListProduce(Produce produce)
        {
            if (produce == null) throw new InvalidListingException("Produce cannot be null.");
            if (_farmDao.GetFarmById(produce.FarmID) == null)
                throw new ArgumentException($"Farm {produce.FarmID} does not exist.");

            return _produceDao.AddProduce(produce);
        }

        public bool DelistProduce(int farmId, int produceId) =>
            _produceDao.DeleteProduceForFarm(farmId, produceId);

        private static void ValidateFarm(Farm farmData)
        {
            if (farmData == null) throw new ArgumentNullException(nameof(farmData));
            if (string.IsNullOrWhiteSpace(farmData.FarmName))
                throw new ArgumentException("FarmName is required.");
        }
    }
}