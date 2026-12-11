using AgroMarket_Console_App.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class Farm
    {
        private string _farmName;
        private readonly List<Produce> _listedProduce = new List<Produce>();

        public Farm() { }

        public Farm(int farmId, string farmName, string region, string ownerName)
        {
            FarmID = farmId;
            FarmName = farmName;
            Region = region;
            OwnerName = ownerName;
        }

        public int FarmID { get; set; }

        public string FarmName
        {
            get => _farmName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("FarmName is required.");
                _farmName = value;
            }
        }

        public string Region { get; set; }

        public string OwnerName { get; set; }

        // Read-only view: outside code must use ListProduce / DelistProduce (encapsulation).
        public IReadOnlyList<Produce> ListedProduce => _listedProduce;

        public void ListProduce(Produce produce)
        {
            if (produce == null) throw new InvalidListingException("Produce cannot be null.");
            produce.FarmID = FarmID;
            _listedProduce.Add(produce);
        }

        public bool DelistProduce(int produceId) =>
           _listedProduce.RemoveAll(p => p.ProduceID == produceId) > 0;

        public override string ToString() => $"[{FarmID}] {FarmName} ({Region}) - Owner: {OwnerName}";


    }
}
