using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShopDB.Models;

public class Espresso : ICoffee
{
    // Lambda expressions
    //public string GetName() => "Espresso";
    public string GetDescription()  
    {
        return "Espresso";
    }
    public decimal GetCost()
    {
        return 40.00m;
    }
}

public class Cappuccino : ICoffee
{
    public string GetDescription()
    {
        return "Cappuccino";
    }
    public decimal GetCost()
    {
        return 50.00m;
    }
}

public class Latte : ICoffee
{
    public string GetDescription()
    {
        return "Latte";
    }
    public decimal GetCost()
    {
        return 60.00m;
    }
}