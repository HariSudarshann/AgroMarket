using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class NonPerishable : Produce
    {
        public NonPerishable() { }

        public NonPerishable(int produceId, int farmId, string cropName, decimal quantityKg,
                             decimal pricePerKg, DateTime harvestDate, DateTime bestBeforeDate)
            : base(produceId, farmId, cropName, quantityKg, pricePerKg, harvestDate, bestBeforeDate) { }

        public override decimal CalculateSalePrice() => PricePerKg;

        public override string GetStorageType() => "Non-perishable";
    }
}
