using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShopDB.Models;

public interface IDiscountStrategy
{
    decimal ApplyDiscount(decimal totalAmount);
}

public class NoDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal totalAmount)
    {
        return totalAmount; // No discount applied
    }
}

public class HappyHourDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal totalAmount) => totalAmount * 0.90m; // 10% discount
}