using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public readonly record struct Money(decimal Amount, string Currency = "INR")
    {
        public Money Add(Money other)
        {
            if (other.Currency != Currency)
                throw new InvalidOperationException("Cannot add amounts in different currencies.");
            return new Money(Amount + other.Amount, Currency);
        }

        public override string ToString() => $"{Currency} {Amount:N2}";
    }
}

