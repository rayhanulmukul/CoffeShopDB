using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShopDB.Models
{
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }
}
