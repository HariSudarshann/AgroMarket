using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class Perishable: Produce , IDiscountable
    {
        private const int NearExpiryWindowDays = 3;
        private const decimal NearExpiryDiscountPercent = 20m;
        private int _shelfLifeDays;


        public Perishable() { }

        public Perishable(int produceId, int farmId, string cropName, decimal quantityKg,
                          decimal pricePerKg, DateTime harvestDate, DateTime bestBeforeDate, int shelfLifeDays)
            : base(produceId, farmId, cropName, quantityKg, pricePerKg, harvestDate, bestBeforeDate)
        {
            ShelfLifeDays = shelfLifeDays;
        }


        public int ShelfLifeDays
        {
            get => _shelfLifeDays;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Shelf life must be positive.");
                _shelfLifeDays = value;
            }
        }
        public decimal ApplyDiscountIfNearExpiry()
        {
            decimal price = PricePerKg;
            if (IsNearExpiry(NearExpiryWindowDays))
            {
                price = PricePerKg * (1 - NearExpiryDiscountPercent / 100m);
            }
            return Math.Round(price, 2);
        }

        public override decimal CalculateSalePrice() => ApplyDiscountIfNearExpiry();

        public override string GetStorageType() => $"Perishable, shelf life {ShelfLifeDays} days";
    }
}
