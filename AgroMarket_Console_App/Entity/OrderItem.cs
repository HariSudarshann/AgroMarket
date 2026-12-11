using AgroMarket_Console_App.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public class OrderItem
    {
        private decimal _quantityKg;

        public OrderItem() { }

        public OrderItem(int orderItemId, int orderId, Produce produce, decimal quantityKg)
        {
            OrderItemID = orderItemId;
            OrderID = orderId;
            Produce = produce;
            QuantityKg = quantityKg;
        }

        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public Produce Produce { get; set; }             // composition: an OrderItem "has-a" Produce

        // Business rule: quantity must be greater than zero.
        public decimal QuantityKg
        {
            get => _quantityKg;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be greater than zero.");
                _quantityKg = value;
            }
        }

        // Checks run before the item is added to an order.
        public void ValidateForOrder()
        {
            if (Produce == null) throw new ArgumentException("An order item needs a produce listing.");
            if (Produce.IsExpired)
                throw new ProduceExpiredException($"{Produce.CropName} is already past its best-before date.");
            if (QuantityKg > Produce.QuantityKg)
                throw new InsufficientProduceException(
                    $"{QuantityKg} kg of {Produce.CropName} requested but only {Produce.QuantityKg} kg is listed.");
        }

        // Uses the subtype's own sale price (polymorphism: discounts apply automatically).
        public Money Subtotal() => new Money(Math.Round(QuantityKg * Produce.CalculateSalePrice(), 2));

        public override string ToString() =>
            $"Item {OrderItemID} | Order {OrderID} | {Produce?.CropName} x {QuantityKg} kg";

    }
}
