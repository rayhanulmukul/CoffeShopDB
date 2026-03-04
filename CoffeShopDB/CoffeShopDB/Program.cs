using CoffeShopDB.Models;
using CoffeShopDB.Patterns;
using Microsoft.Data.SqlClient;

namespace CoffeShopDB;

class Program
{
    static void Main(string[] args)
    {
        //ICoffee myCoffee = new Espresso();
        //Console.WriteLine($"Order: {myCoffee.GetDescription()}");
        //Console.WriteLine($"Price: ${myCoffee.GetCost()}");

        // Factory Pattern
        ICoffee myCoffe = CoffeeFactory.CreateCoffee("Latte");

        // Decorator Pattern
        myCoffe = new MilkDecorator(myCoffe);
        myCoffe = new SugarDecorator(myCoffe);

        // Strategy Pattern
        IDiscountStrategy discount = new HappyHourDiscountStrategy();
        decimal discountedPrice = discount.ApplyDiscount(myCoffe.GetCost());

        // Adapter
        IInvoice invoice = new InvoiceAdapter(new LegacyInvoice());
        Console.WriteLine(invoice.GenerateInvoice(discountedPrice, "John Doe"));

        Console.WriteLine($"Order: {myCoffe.GetDescription()}");
        Console.WriteLine($"Price: ${myCoffe.GetCost()}");
        Console.WriteLine($"Discounted Price: ${discountedPrice:0.00}");


        try
        {
            using var connection = SqlDbConnection.Instance.CreateConnection();
            connection.Open();

            // INSERT
            string insertQuery = "INSERT INTO Orders (CustomerId, OrderDate, TotalAmount) OUTPUT INSERTED.Id VALUES (@CustomerId, @OrderDate, @TotalAmount)";
            using var insertCommand = new SqlCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@CustomerId", 1);
            insertCommand.Parameters.AddWithValue("@OrderDate", DateTime.Now);
            insertCommand.Parameters.AddWithValue("@TotalAmount", discountedPrice);

            int newOrderId = (int)insertCommand.ExecuteScalar();
            Console.WriteLine($"New Order ID: {newOrderId}");

            // Update
            string updateQuery = "UPDATE Orders SET TotalAmount = TotalAmount + 10 WHERE Id = @id";
            using var updateCommand = new SqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@id", newOrderId);
            updateCommand.ExecuteNonQuery();
            Console.WriteLine($"Order ID {newOrderId} updated with new total amount.");

            // Get
            string selectQuery = "SELECT Id, CustomerId, TotalAmount, OrderDate From Orders";
            using var selectCommand = new SqlCommand(selectQuery, connection);
            using var reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Order ID: {reader["Id"]} | Customer ID: {reader["CustomerId"]} | Total Amount: {reader["TotalAmount"]} | Order Date: {reader["OrderDate"]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database operation failed: {ex.Message}");
        }
    }
}