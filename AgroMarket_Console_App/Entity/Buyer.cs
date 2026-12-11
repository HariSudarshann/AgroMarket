using AgroMarket_Console_App.Exceptions;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class Buyer
    {   
        private string _contactEmail;
        private readonly List<Order> _orderHistory = new List<Order>();

        public Buyer() { }

        public Buyer(int buyerId, string businessName, string contactEmail, string city)
        {
            BuyerID = buyerId;
            BusinessName = businessName;
            ContactEmail = contactEmail;
            City = city;
        }

        public int BuyerID { get; set; }
        public string BusinessName { get; set; }
        public string City { get; set; }

        // Business rule: the email must contain exactly one '@'.
        public string ContactEmail
        {
            get => _contactEmail;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Count(c => c == '@') != 1)
                    throw new ArgumentException("ContactEmail must contain a single '@'.");
                _contactEmail = value;
            }
        }

        public IReadOnlyList<Order> OrderHistory => _orderHistory;

        public void PlaceOrder(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Items.Count == 0)
                throw new EmptyOrderException("An order must contain at least one item.");

            order.Buyer = this;
            order.Status = "Placed";
            _orderHistory.Add(order);   
        }

        public override string ToString() => $"[{BuyerID}] {BusinessName} ({City}) - {ContactEmail}";




    }
}
