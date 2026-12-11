using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Entity
{
    public interface IDiscountable
    {
        decimal ApplyDiscountIfNearExpiry();

    }

}
