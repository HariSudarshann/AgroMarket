using AgroMarket_Console_App.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public abstract class Produce
    {
        private decimal _quantityKg;
        private decimal _pricePerKg;
        private DateTime _harvestDate;
        private DateTime _bestBeforeDate;

        protected Produce() { }

        protected Produce(int produceId, int farmId, string cropName, decimal quantityKg,
                          decimal pricePerKg, DateTime harvestDate, DateTime bestBeforeDate)
        {
            ProduceID = produceId;
            FarmID = farmId;
            CropName = cropName;
            HarvestDate = harvestDate;      // set harvest first, so the best-before check can use it
            QuantityKg = quantityKg;
            PricePerKg = pricePerKg;
            BestBeforeDate = bestBeforeDate;
        }

        public int ProduceID { get; set; }
        public int FarmID { get; set; }
        public string CropName { get; set; }

        // Business rule: quantity can never be negative.
        public decimal QuantityKg
        {
            get => _quantityKg;
            set
            {
                if (value < 0) throw new InvalidListingException("QuantityKg can never be negative.");
                _quantityKg = value;
            }
        }

        public decimal PricePerKg
        {
            get => _pricePerKg;
            set
            {
                if (value < 0) throw new InvalidListingException("PricePerKg cannot be negative.");
                _pricePerKg = value;
            }
        }

        public DateTime HarvestDate
        {
            get => _harvestDate;
            set => _harvestDate = value;
        }

        // Business rule: best-before date cannot be earlier than harvest date.
        public DateTime BestBeforeDate
        {
            get => _bestBeforeDate;
            set
            {
                if (value.Date < _harvestDate.Date)
                    throw new InvalidListingException("BestBeforeDate cannot be before HarvestDate.");
                _bestBeforeDate = value;
            }
        }

        public bool IsExpired => BestBeforeDate.Date < DateTime.Today;


        // True when the best-before date falls between today and today + days.
        public bool IsNearExpiry(int days)
        {
            int daysLeft = (BestBeforeDate.Date - DateTime.Today).Days;
            return daysLeft >= 0 && daysLeft <= days;
        }   


        public void ReduceStock(decimal kg)
        {
            if (kg <= 0) throw new ArgumentOutOfRangeException(nameof(kg), "Quantity must be greater than zero.");
            if (kg > _quantityKg)
                throw new InsufficientProduceException(
                    $"Only {_quantityKg} kg of {CropName} is listed; {kg} kg was requested.");
            _quantityKg -= kg;
        }

        // Polymorphism: each subtype answers these in its own way.
        public abstract string GetStorageType();
        public abstract decimal CalculateSalePrice();

        public override string ToString() =>
            $"[{ProduceID}] {CropName} | {QuantityKg} kg | {PricePerKg:N2}/kg | {GetStorageType()}";

    }
}
