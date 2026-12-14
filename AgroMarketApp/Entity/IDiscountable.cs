using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Entity
{
    public interface IDiscountable
    {
        decimal ApplyDiscountIfNearExpiry();

    }

}
