using System;
using System.Collections.Generic;
using System.Text;
namespace CoffeShopDB.Models;

public abstract class CoffeeDecorator : ICoffee
{
    protected ICoffee _coffee;
    public CoffeeDecorator(ICoffee coffee)
    {
        _coffee = coffee;
    }
    public virtual string GetDescription() => _coffee.GetDescription();
    public virtual decimal GetCost()
    {
        return _coffee.GetCost();
    }
}

public class MilkDecorator : CoffeeDecorator
{
    public MilkDecorator(ICoffee coffee) : base(coffee) { }
    public override string GetDescription()
    {
        return $"{_coffee.GetDescription()} + Milk";
    }
    public override decimal GetCost()
    {
        return _coffee.GetCost() + 10.00m;
    }
}

public class SugarDecorator : CoffeeDecorator
{
    public SugarDecorator(ICoffee coffee) : base(coffee) { }
    public override string GetDescription()
    {
        return $"{_coffee.GetDescription()} + Sugar";
    }
    public override decimal GetCost()
    {
        return _coffee.GetCost() + 5.00m;
    }
}