using CoffeShopDB.Models;
namespace CoffeShopDB.Patterns;

public static class CoffeeFactory
{
    public static ICoffee CreateCoffee(string type)
    {
        return type switch
        {
            "Espresso" => new Espresso(),
            "Cappuccino" => new Cappuccino(),
            "Latte" => new Latte(),
            _ => throw new ArgumentException("Invalid coffee type")
        };
    }
}