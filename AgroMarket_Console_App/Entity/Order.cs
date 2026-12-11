using AgroMarket_Console_App.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class Order
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();

        public Order() { }

        public Order(int orderId, Buyer buyer, DateTime orderDate, string status = "Placed")
        {
            OrderID = orderId;
            Buyer = buyer;
            OrderDate = orderDate;
            Status = status;
        }

        public int OrderID { get; set; }
        public Buyer Buyer { get; set; }                 // composition: an Order "has-a" Buyer
        public DateTime OrderDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Placed";
        public decimal TotalAmount { get; set; }

        public IReadOnlyList<OrderItem> Items => _items;  // composition: an Order "has-a" list of OrderItems

        public void AddItem(OrderItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            item.ValidateForOrder();     // expiry and stock rules
            _items.Add(item);
        }

        // Used when loading saved data. The rules were already checked when the data was saved.
        public void AttachItem(OrderItem item)
        {
            _items.Add(item);
        }

        public Money CalculateTotal()
        {
            Money total = new Money(0m);
            foreach (var item in _items)
            {
                total = total.Add(item.Subtotal());
            }
            TotalAmount = total.Amount;
            return total;
        }

        public void Confirm()
        {
            if (_items.Count == 0)
                throw new EmptyOrderException("Cannot confirm an order with zero items.");
            Status = "Confirmed";
        }

        public override string ToString() =>
            $"Order {OrderID} | {OrderDate:yyyy-MM-dd} | {Status} | Buyer: {Buyer?.BusinessName} | Total: {TotalAmount:N2}";

    }
}
