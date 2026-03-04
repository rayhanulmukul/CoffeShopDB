using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShopDB.Patterns;

public interface IInvoice
{
    string GenerateInvoice(decimal amount, string customer);

}

public class LegacyInvoice
{
    public string CreateInvoice(decimal amount, string customer)
    {
        return $"Invoice for {customer}: Total Amount = {amount:C}";
    }
}

public class InvoiceAdapter : IInvoice
{
    private readonly LegacyInvoice _legacyInvoice;
    public InvoiceAdapter(LegacyInvoice legacyInvoice)
    {
        _legacyInvoice = legacyInvoice;
    }
    public string GenerateInvoice(decimal amount, string customer)
    {
        // transformation logic if needed
        return _legacyInvoice.CreateInvoice(amount, customer);
    }
}