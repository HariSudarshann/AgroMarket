using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class DeliveryRoute
    {
        private decimal _distanceKm;
        private decimal _estimatedHours;

        public DeliveryRoute() { }

        public DeliveryRoute(int routeId, Farm farm, Buyer buyer, decimal distanceKm, decimal estimatedHours)
        {
            RouteID = routeId;
            Farm = farm;
            Buyer = buyer;
            DistanceKm = distanceKm;
            EstimatedHours = estimatedHours;
        }

        public int RouteID { get; set; }
        public Farm Farm { get; set; }        // composition
        public Buyer Buyer { get; set; }      // composition

        public decimal DistanceKm
        {
            get => _distanceKm;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Distance must be greater than zero.");
                _distanceKm = value;
            }
        }

        public decimal EstimatedHours
        {
            get => _estimatedHours;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Hours must be greater than zero.");
                _estimatedHours = value;
            }
        }

        // Returns the earliest and latest arrival times, with a 15% buffer on the latest one.
        public (DateTime Earliest, DateTime Latest) EstimateDeliveryWindow(DateTime? departure = null)
        {
            DateTime start = departure ?? DateTime.Now;
            DateTime earliest = start.AddHours((double)EstimatedHours);
            DateTime latest = earliest.AddHours((double)EstimatedHours * 0.15);
            return (earliest, latest);
        }

        public override string ToString() =>
            $"Route {RouteID} | {Farm?.FarmName} -> {Buyer?.BusinessName} | {DistanceKm} km | {EstimatedHours} h";
    }
}

